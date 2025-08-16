using StaffManagement.Domain.Models;
using StaffManagement.Domain.ViewModels;
using StaffManagement.Domain.Interfaces.Requests;

namespace StaffManagement.Domain.Interfaces.Infras;

public interface ISXBaseDataService
{
}

public interface ISXCreateAsyncService<TResult, TPayload> : ISXBaseDataService
    where TResult : class
    where TPayload : ISXPayload
{
    Task<TResult> CreateAsync(TPayload payload);
}

public interface ISXUpdateAsyncService<TResult, TPayload> : ISXBaseDataService
    where TResult : class
    where TPayload : ISXPayload
{
    Task<TResult> UpdateAsync(TPayload payload);
}

public interface ISXDeleteAsyncService<TResult> : ISXBaseDataService
    where TResult : class
{
    Task<TResult> DeleteAsync(Guid id);
}

public interface ISXGetObjectService<TResults, TPayload> : ISXBaseDataService
    where TResults : class
    where TPayload : ISXPayload
{
    TResults GetObjects(TPayload payload);
    //ISXGetObjectResult<TResults> GetLookups(TPayload payload);
}

public interface ISXFindByIdService<TResult> : ISXBaseDataService
    where TResult : class
{
    TResult FindById(Guid id);
}

public interface ISXWriterDataService<TResult, TCreateUpdatePayload> : ISXDeleteAsyncService<TResult>, 
    ISXCreateAsyncService<TResult, TCreateUpdatePayload>, ISXUpdateAsyncService<TResult, TCreateUpdatePayload>
    where TResult : class
    where TCreateUpdatePayload : ISXPayload
{
}

public interface ISXReaderDataService<TResult, TResults, TGetPayload> : 
    ISXFindByIdService<TResult>, ISXGetObjectService<TResults, TGetPayload>
    where TResult : class
    where TResults : class
    where TGetPayload : ISXGetPayload
{
}

public interface ISXDataService<TResult, TCreateUpdatePayload, TResults, TGetPayload> :
    ISXReaderDataService<TResult, TResults, TGetPayload>, ISXWriterDataService<TResult, TCreateUpdatePayload>
    where TResult : class
    where TResults : class
    where TCreateUpdatePayload : ISXPayload
    where TGetPayload : ISXGetPayload
{
}
