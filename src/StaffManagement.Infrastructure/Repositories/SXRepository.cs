using System.Linq.Expressions;
using StaffManagement.Domain.Interfaces.Infras;
using StaffManagement.Domain.Interfaces.Records;
using StaffManagement.Domain.Interfaces.Security;
using StaffManagement.Domain.Models;
using StackExchange.Redis;
using StaffManagement.Infrastructure.Services;

namespace StaffManagement.Infrastructure.Repositories;

public class SXRepository<TEntity> : ISXRepository<TEntity> where TEntity : class
{
    readonly ISXApplicationDbService dbService;

    public SXRepository(ISXApplicationDbService dbService)
    {
        this.dbService = dbService;
    }

    public ISXSecuritySystem SecuritySystem => dbService.SecuritySystem;

    public virtual async Task CreateAsync(TEntity entity)
    {
        var model = (ISXRecordBase)entity;

        model.CreateBy = SecuritySystem.Username;
        model.CreatedById = SecuritySystem.UserId;

        await dbService.SaveChangeAsync(model);
    }

    public virtual TEntity CreateObject()
    {
        return dbService.CreateObject<TEntity>();
    }

    public virtual async Task UpdateAsync(TEntity entity)
    {
        var model = (ISXRecordBase)entity;

        model.UpdatedBy = SecuritySystem.Username;
        model.UpdatedById = SecuritySystem.UserId;

        await dbService.SaveChangeAsync(model);
    }

    public virtual async Task DeleteAsync(TEntity entity)
    {
        var model = (ISXRecordBase)entity;

        model.DeletedBy = SecuritySystem.Username;
        model.DeletedById = SecuritySystem.UserId;

        await dbService.DeleteAsync(model);
    }

    public virtual TEntity FindObject(Expression<Func<TEntity, bool>> criteria)
    {
        return dbService.FindQuery(criteria);
    }

    public virtual TEntity FindObjectByKey(object key)
    {
        return dbService.FindObjectByKey<TEntity>(key);
    }

    protected virtual IQueryable<TEntity> Ordered(IQueryable<TEntity> results, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy)
    {
        if (results == null)
        {
            return Enumerable.Empty<TEntity>().AsQueryable(); 
        }
        else if (orderBy != null)
        {
            return orderBy(results);
        }
        else
        {
            return results;
        }
    }

    public virtual ISXGetObjectResult<TEntity> GetObjects(SXExpressionModel<TEntity> expressionModel)
    {
        var results = dbService.GetQuery(expressionModel?.Expression);
        results = Ordered(results, expressionModel?.Order);

        int total = results?.Count() ?? 0;

        if (expressionModel.UsePaging)
        {
           
            int totalPages = (int)Math.Ceiling((double)total / expressionModel.PageSize);
            results = results.Skip(expressionModel.PageIndex * expressionModel.PageSize).Take(expressionModel.PageSize);

            return new SXGetObjectResult<TEntity>(total, totalPages, true, results);
        }
        else
        {
            return new SXGetObjectResult<TEntity>(total, 1, false, results);
        }
    }
}
