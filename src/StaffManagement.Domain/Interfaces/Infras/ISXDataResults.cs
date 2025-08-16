namespace StaffManagement.Domain.Interfaces.Infras;

public interface ISXBaseResult<TResult, TDto> 
    where TResult : class
    where TDto : class
{
    TResult Value { get; }
    TDto View(params object[] args);
}

public interface ISXResult<TResult, TDto> : ISXBaseResult<TResult, TDto>
    where TResult : class
    where TDto : class
{
}

public interface ISXBaseResults
{
    int PageIndex { get; }
    int PageSize { get; }
    int TotalItem { get; }
    int TotalPage { get; }
}

public interface ISXResults<TResult, TDto> : 
    ISXBaseResult<IReadOnlyCollection<TResult>, IReadOnlyCollection<TDto>>, ISXBaseResults
    where TResult : class
    where TDto : class
{
}