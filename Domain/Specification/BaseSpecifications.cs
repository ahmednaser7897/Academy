using System.Linq.Expressions;
using Domain.Abstraction;
using Domain.AppConstants;
using Domain.Interfaces.Specification;


namespace Domain.Specification;
// we can use this class to create specifications for our entities,
//  which can be used to filter, sort, and paginate the data returned from the repository.
// The BaseSpecifications class is an abstract class that implements the ISpecification interface, which defines the contract for specifications.
// The BaseSpecifications class provides methods for adding criteria, includes, order by expressions, and pagination to the specification.
// The class is generic and can be used with any entity type that implements the IEntity interface, which defines the contract for entities with a primary key of type TKey.
// The BaseSpecifications class can be extended to create custom specifications for specific entities, allowing for flexible and reusable query logic.
// Expression vs Func: 
// Expression is used to represent code in a tree-like data structure, allowing for analysis and manipulation of the code itself. 
// Func is a delegate that represents a method that can be executed, allowing for dynamic invocation of methods at runtime.
// we use Expression in specifications to define query criteria that can be translated into SQL queries by the underlying ORM (Object-Relational Mapping) framework, such as Entity Framework.
public abstract class BaseSpecifications<TEntity, TKey>
: ISpecification<TEntity, TKey>
where TEntity : IEntity<TKey>
{

    protected BaseSpecifications()
    {
        //default spec = get all entities
        Criteria = _ => true;
    }

    //Applay where condition
    public Expression<Func<TEntity, bool>>? Criteria { get; private set; }
    public void AddCriteria(Expression<Func<TEntity, bool>> criteria)
    {
        //custom spec = user criteria
        Criteria = criteria;
    }

    public List<Expression<Func<TEntity, object>>> Includes { get; } = [];
    public void AddInclude(Expression<Func<TEntity, object>> include)
    {
        Includes.Add(include);
    }

    //Applay order by
    public List<OrderExpression<TEntity>> OrderBy { get; } = [];
    public void AddOrderBy(Expression<Func<TEntity, object>> orderBy, bool isdesc = false)
    {
        OrderBy.Add(new OrderExpression<TEntity> { OrderBy = orderBy, IsDescending = isdesc });
    }

    //Apply pagination
    public int? Take { get; private set; }
    public int? Skip { get; private set; }
    public bool IsPaginationEnabled { get; private set; }
    public void AddPagination(int? PageNumber, int? PageSize)// Pagesize=10,PageNumber=3 ==> Skip=20,Take=10
    {
        if (PageSize == null || PageSize <= 0)
        {
            PageSize = MyAppConstants.PaginationPageSize;
        }
        if (PageNumber != null && PageNumber > 0)
        {
            Skip = PageSize * (PageNumber - 1);
            Take = PageSize;
            IsPaginationEnabled = true;
        }
    }
}


