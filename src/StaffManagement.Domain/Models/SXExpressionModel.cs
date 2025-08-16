using System.Linq.Expressions;
using StaffManagement.Domain.Utils;

namespace StaffManagement.Domain.Models;

public interface ISXExpressionModel<TEntity> where TEntity : class
{
    Expression<Func<TEntity, bool>> Expression { get; set; }
    public Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> Order { get; set; }
    bool UsePaging { get; set; }
    int PageIndex { get; set; }
    int PageSize { get; set; }
}

public class SXExpressionModel<TEntity> : ISXExpressionModel<TEntity> where TEntity : class
{
    public Expression<Func<TEntity, bool>> Expression { get; set; }
    public Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> Order { get; set; }
    public bool UsePaging { get; set; } = false;
    public int PageIndex { get; set; } = SXPaginationUtil.DefaultPageIndex;
    public int PageSize { get; set; } = SXPaginationUtil.DefaultPageSize;
}
