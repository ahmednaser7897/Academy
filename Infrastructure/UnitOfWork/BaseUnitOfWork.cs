using Domain.Abstraction;
using Domain.Exceptions;
using Domain.Interfaces.Repositories;
using Domain.Interfaces.UnitOfWork;
using Infrastructure.Contexts;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.UnitOfWork;
// The IUnitOfWork interface defines the contract for a unit of work pattern, 
// which is used to manage transactions and coordinate the work of multiple repositories.
// It provides methods for beginning, committing, and rolling back transactions,
// as well as a method for saving changes to the database.
// The GetRepository method allows for retrieving a repository for a specific entity type,
// enabling the unit of work to manage multiple repositories and their operations within a single transaction.
// the most important part of the unit of work pattern is saving memory by 2 ways:
// 1- by using a dictionary to hold the repositories for different entity names, which allows
//  for lazy initialization of repositories, 
//  meaning that a repository is only created when it is first requested.
//  and will be reused throughout the lifetime of the unit of work.
// 2- by using the same instance of the DbContext for all repositories,
//  which ensures that all changes made to the entities are tracked 
//  and persisted in a single transaction
public class BaseUnitOfWork : IUnitOfWork
{
    private IDbContextTransaction? _transaction;
    private readonly AppDbContext _context;
    // A dictionary to hold the repositories for different entity names.
    // This allows for lazy initialization of repositories, meaning that a repository is only created when it is first requested.
    // The key is the name of the entity, and the value is the repository instance for that entity type.
    // This approach helps in managing multiple repositories in a single unit of work, 
    // and it ensures that each repository is only created once and reused throughout the lifetime of the unit of work.
    private readonly Dictionary<string, object> _repositories = [];

    public BaseUnitOfWork(AppDbContext context)
    {
        _context = context;
    }
    public IBaseRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : IEntity<TKey>
    {
        //get the type name of the entity
        var entityType = typeof(TEntity).Name;
        //check if the repository for the entity type already exists in the dictionary
        if (_repositories.ContainsKey(entityType))
        {
            //if it exists, return the existing repository
            return (IBaseRepository<TEntity, TKey>)_repositories[entityType];
        }
        //if it does not exist, create a new repository instance for the entity type
        var repository = new BaseRepository<TEntity, TKey>(_context);
        _repositories[entityType] = repository;
        return repository;
    }

    public async Task<List<TResult>> ExecuteSqlInterpolatedAsync<TResult>(FormattableString sql) where TResult : class
    {
        return await _context.Database
            .SqlQuery<TResult>(sql)
            .AsNoTracking()
            .ToListAsync();
    }
    public async Task<int> ExecuteSqlCommandAsync(string sql, params object[] parameters)
    {
        return await _context.Database.ExecuteSqlRawAsync(sql, parameters);
    }

    public Task<int> Complete()
    {
        return _context.SaveChangesAsync();
    }
    public async Task BeginTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {

            throw new BadRequestException(
                "A transaction is already active.");
        }


        _transaction = await _context.Database
            .BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
        {
            throw new BadRequestException(
                "No active transaction.");
        }

        try
        {
            await _transaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
            return;

        try
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    // Implement the IDisposable interface
    // This allows for proper resource management and cleanup of unmanaged resources.
    public virtual void Dispose()
    {
        // Prevent multiple disposes
        GC.SuppressFinalize(this);

        // Dispose the DbContext
        _transaction?.Dispose();
        _context.Dispose();
    }
    // Implement the IAsyncDisposable interface
    // This allows for asynchronous disposal of resources, 
    // which is useful for releasing unmanaged resources or performing cleanup operations 
    // that may involve I/O operations.
    public async ValueTask DisposeAsync()
    {
        // Prevent multiple disposes
        GC.SuppressFinalize(this);

        // Dispose the DbContext
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
        }
        await _context.DisposeAsync();
    }
}
