using StaffManagement.Domain.Models;

namespace StaffManagement.Domain.Interfaces.Infras;

public interface ISXActionContainer
{
}

public interface ISXBaseAction
{
}

public interface ISXAction<TEntity, TPayload> : ISXBaseAction where TEntity : class
{
    TEntity Execute(TPayload payload, params object[] args);
}

public interface ISXGetObjectAction<TEntity, TPayload> : ISXBaseAction where TEntity : class
{
    ISXGetObjectResult<TEntity> Execute(TPayload payload, params object[] args);
}

//public interface ISXAction<TEntity> : ISXAction<TEntity, object> where TEntity : class
//{
//}

public interface ISXActionAsync<TEntity, TPayload> : ISXBaseAction where TEntity : class
{
    Task<TEntity> ExecuteAsync(TPayload payload, params object[] args);
}

//public interface ISXActionAsync<TEntity> : ISXActionAsync<TEntity, object> where TEntity : class
//{
//}
