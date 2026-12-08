using Domain.Abstraction;
using Domain.Interfaces.Repositories;

namespace Domain.Interfaces.UnitOfWork;

public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    public IBaseRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : IEntity<TKey>;

    Task BeginTransactionAsync(
       CancellationToken cancellationToken = default);

    Task CommitTransactionAsync(
        CancellationToken cancellationToken = default);

    Task RollbackTransactionAsync(
        CancellationToken cancellationToken = default);

    Task<int> ExecuteSqlCommandAsync(string sql, params object[] parameters);

    Task<List<TResult>> ExecuteSqlInterpolatedAsync<TResult>(FormattableString sql) where TResult : class;

    public Task<int> Complete();
}
