using Domain.Abstraction;
using Domain.Interfaces.Repositories;
using Domain.Interfaces.Specification;
using Infrastructure.Contexts;
using Infrastructure.Specification;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;
// The BaseRepository class is a generic repository implementation that provides basic CRUD operations for entities of type TEntity with a primary key of type TKey.
// It implements the IBaseRepository interface, which defines the contract for repository operations.
// The BaseRepository class uses Entity Framework Core's DbContext to interact with the database and perform operations on the underlying data store.
// The class provides methods for adding, retrieving, updating, and deleting entities, as well as methods for counting entities and executing queries with specifications.

public class BaseRepository<TEntity, TKey>
: IBaseRepository<TEntity, TKey>
where TEntity : IEntity<TKey>
{
    public BaseRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<TEntity>();
    }

    protected readonly AppDbContext _context;
    private readonly DbSet<TEntity> _dbSet;

    public async Task<bool> Add(TEntity model)
    {
        await _dbSet.AddAsync(model);
        return true;
    }

    public async Task<IReadOnlyList<TEntity>> GetAll()
    {
        var value = await _dbSet.AsNoTracking().ToListAsync();
        return value;
    }

    public async Task<TEntity?> GetById(TKey id)
    {
        var value = await _dbSet.AsNoTracking().FirstOrDefaultAsync(x => x.Id.Equals(id));
        return value;
    }

    public async Task<bool> Remove(TKey id)
    {
        var model = await GetById(id);
        if (model != null)
        {
            _dbSet.Remove(model);
            return true;
        }
        return false;
    }

    public async Task<bool> Update(TEntity model)
    {
        _dbSet.Update(model);
        return true;
    }
    public async Task<int> Count()
    {
        var value = await _dbSet.AsNoTracking().CountAsync();
        return value;
    }

    //=======================================================

    public async Task<IReadOnlyList<TEntity>> GetAllWithSpec(
        ISpecification<TEntity, TKey> spec)
    {
        var baseQuery = _dbSet.AsNoTracking();
        return await SpecificationEvaluator.GenerateQuery<TEntity, TKey>(
            baseQuery,
            spec
        ).ToListAsync();
    }

    public async Task<TEntity?> GetByIdWithSpec(
        ISpecification<TEntity, TKey> spec,
        TKey id)
    {
        return (await GetAllWithSpec(spec)).FirstOrDefault(x => x.Id.Equals(id));
    }

    public async Task<int> CountWithSpec(ISpecification<TEntity, TKey> spec)
    {
        var value = (await GetAllWithSpec(spec)).Count;
        System.Console.WriteLine($"Count With Specification is {value}");
        return value;
    }
    //=======================================================
    public async Task<bool> SaveChangesAsync()
    {
        var result = await _context.SaveChangesAsync() > 0;
        return result;
    }
}

