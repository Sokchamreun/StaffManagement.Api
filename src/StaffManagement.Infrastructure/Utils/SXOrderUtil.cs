using StaffManagement.Domain.Interfaces.Infras;
using StaffManagement.Domain.Interfaces.Records;

namespace StaffManagement.Infrastructure.Utils;

public class SXOrderUtil
{
    public static Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> OrderCreatedDate<TEntity>() where TEntity : ISXRecordBase
    {
        return queryable => queryable.OrderBy(x => x.CreatedAt);
    }

    public static Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> OrderCreatedDateDescending<TEntity>() where TEntity : ISXRecordBase
    {
        return queryable => queryable.OrderByDescending(x => x.CreatedAt);
    }

    public static Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> OrderSortIndex<TEntity>() where TEntity : ISXSortIndex
    {
        return queryable => queryable.OrderBy(x => x.SortIndex);
    }

    public static Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> OrderDescription<TEntity>() where TEntity : ISXDescription
    {
        return queryable => queryable.OrderBy(x => x.DescriptionEn).ThenBy(x => x.DescriptionEn);
    }

    public static Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> OrderSortIndexDescription<TEntity>() where TEntity : ISXSortIndex, ISXDescription
    {
        return queryable => queryable.OrderBy(x => x.SortIndex).ThenBy(x => x.DescriptionEn).ThenBy(x => x.DescriptionEn);
    }
}
