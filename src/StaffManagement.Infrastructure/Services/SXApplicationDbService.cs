using DevExpress.Xpo;
using StaffManagement.Domain.Interfaces.Infras;
using StaffManagement.Domain.Interfaces.Security;
using StaffManagement.Domain.Models;
using StaffManagement.Infrastructure;
using System.Linq.Expressions;

namespace StaffManagement.Infrastructure.Services;

public interface ISXApplicationDbService : ISXDbService
{
}

public class SXApplicationDbService : ISXApplicationDbService
{
    readonly SXUnitOfWork unitOfWork;
    readonly ISXSecuritySystem securitySystem;
    private bool disposed = false;

    public SXApplicationDbService(SXUnitOfWork unitOfWork, ISXSecuritySystem securitySystem)
    {
        this.unitOfWork = unitOfWork;
        this.securitySystem = securitySystem;
    }

    public ISXSecuritySystem SecuritySystem => securitySystem;

    public void CommitChange()
    {
        unitOfWork.CommitChanges();
    }

    public TEntity CreateObject<TEntity>()
    {
        var result = (TEntity)Activator.CreateInstance(typeof(TEntity), unitOfWork);
        return result;
    }

    public async Task DeleteAsync<TEntity>(TEntity entity)
    {
        await unitOfWork.DeleteAsync(entity);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    // Protected implementation of Dispose pattern.
    protected virtual void Dispose(bool disposing)
    {
        if (disposed)
        {
            return;
        }

        if (disposing)
        {
            unitOfWork?.Dispose();
        }

        disposed = true;
    }

    ~SXApplicationDbService()
    {
        Dispose(false);
    }

    public int ExecuteNonQuery(string sql)
    {
        return unitOfWork.ExecuteNonQuery(sql);
    }

    public async Task<int> ExecuteNonQueryAsync(string sql)
    {
        var results = await unitOfWork.ExecuteNonQueryAsync(sql);
        return results;
    }

    public IEnumerable<SXSelectStatementResult> ExecuteQuery(string sql)
    {
        var results = new List<SXSelectStatementResult>();

        var selectedData = unitOfWork.ExecuteQuery(sql);
        if (selectedData != null)
        {
            var resultSets = selectedData.ResultSet;
            foreach (var resultSet in resultSets)
            {
                var resultRows = resultSet.Rows.Select(s => new SXSelectStatementResultRow(s.Values));
                var result = new SXSelectStatementResult([.. resultRows]);
                results.Add(result);
            }
        }

        return results;
    }

    public async Task<IEnumerable<SXSelectStatementResult>> ExecuteQueryAsync(string sql)
    {
        var results = new List<SXSelectStatementResult>();

        var selectedData = await unitOfWork.ExecuteQueryAsync(sql);
        if (selectedData != null)
        {
            var resultSets = selectedData.ResultSet;
            foreach (var resultSet in resultSets)
            {
                var resultRows = resultSet.Rows.Select(s => new SXSelectStatementResultRow(s.Values));
                var result = new SXSelectStatementResult([.. resultRows]);
                results.Add(result);
            }
        }

        return results;
    }

    public TEntity FindObjectByKey<TEntity>(object key)
    {
        ParameterExpression parameter = Expression.Parameter(typeof(TEntity), "e");
        MemberExpression property = Expression.Property(parameter, "Id");
        ConstantExpression constant = Expression.Constant(key);
        BinaryExpression equality = Expression.Equal(property, constant);

        Expression<Func<TEntity, bool>> expression =
            Expression.Lambda<Func<TEntity, bool>>(equality, parameter);

        return FindQuery(expression);
    }

    public TEntity FindQuery<TEntity>(Expression<Func<TEntity, bool>> criteria)
    {
        var results = GetQuery(criteria);
        return results.FirstOrDefault();
    }

    public IQueryable<TEntity> GetQuery<TEntity>(Expression<Func<TEntity, bool>> criteria)
    {
        var results = criteria != null ? unitOfWork.Query<TEntity>().Where(criteria) : unitOfWork.Query<TEntity>();
        return results;
    }

    public async Task SaveChangeAsync<TEntity>(TEntity entity)
    {
        await unitOfWork.SaveAsync(entity);
    }

    public bool Any<TEntity>(Expression<Func<TEntity, bool>> criteria)
    {
        var results = GetQuery(criteria);
        return results.Any();
    }
}
