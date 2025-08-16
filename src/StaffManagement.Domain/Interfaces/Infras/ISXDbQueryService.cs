using System.Linq.Expressions;
using StaffManagement.Domain.Models;

namespace StaffManagement.Domain.Interfaces.Infras;

public interface ISXDbQueryService: ISXDbBaseService
{
    TEntity FindObjectByKey<TEntity>(object key);
    TEntity FindQuery<TEntity>(Expression<Func<TEntity, bool>> criteria);
    IQueryable<TEntity> GetQuery<TEntity>(Expression<Func<TEntity, bool>> criteria);
    IEnumerable<SXSelectStatementResult> ExecuteQuery(string sql);
    Task<IEnumerable<SXSelectStatementResult>> ExecuteQueryAsync(string sql);
    int ExecuteNonQuery(string sql);
    Task<int> ExecuteNonQueryAsync(string sql);
    bool Any<TEntity>(Expression<Func<TEntity, bool>> criteria);
}
