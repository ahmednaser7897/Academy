using Domain.Abstraction;
using Domain.Interfaces.Specification;

namespace Domain.Interfaces.Repositories;

public interface IBaseRepository<TEntity, TKey> where TEntity : IEntity<TKey>
{
    //Basic Repository operations Async with not use specification pattern
    Task<TEntity?> GetById(TKey id);
    //IReadOnlyList is used to return a read-only collection of entities, 
    // which means that the caller cannot modify the collection directly. 
    //This is useful for encapsulation and ensuring that the internal state of the repository 
    // is not altered by external code.
    Task<IReadOnlyList<TEntity>> GetAll();
    Task<bool> Add(TEntity model);
    Task<bool> Update(TEntity model);
    Task<bool> Remove(TKey id);
    Task<int> Count();
    //---------------------------------------------
    //Basic Repository operations Async with use specification pattern
    Task<TEntity?> GetByIdWithSpec(ISpecification<TEntity, TKey> spec, TKey id);
    Task<IReadOnlyList<TEntity>> GetAllWithSpec(ISpecification<TEntity, TKey> spec);
    Task<int> CountWithSpec(ISpecification<TEntity, TKey> Spec);
    //---------------------------------------------
    Task<bool> SaveChangesAsync();
    //---------------------------------------------
}
