using System.Linq.Expressions;
using StaffManagement.Domain.Interfaces.Security;
using StaffManagement.Domain.Models;

namespace StaffManagement.Domain.Interfaces.Infras;

public interface ISXBaseRepository
{
    ISXSecuritySystem SecuritySystem { get; }
}

public interface ISXReaderRepository<TEntity> : ISXBaseRepository where TEntity : class
{
    TEntity FindObjectByKey(object key);
    TEntity FindObject(Expression<Func<TEntity, bool>> criteria);
    ISXGetObjectResult<TEntity> GetObjects(SXExpressionModel<TEntity> expressionModel);
}

public interface ISXWriterRepository<TEntity> : ISXBaseRepository
{
    TEntity CreateObject();
    Task CreateAsync(TEntity entity);
    Task UpdateAsync(TEntity entity);
    Task DeleteAsync(TEntity entity);
}

public interface ISXRepository<TEntity> : ISXReaderRepository<TEntity>, ISXWriterRepository<TEntity> where TEntity : class
{
}
