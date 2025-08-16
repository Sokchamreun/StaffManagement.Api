using StaffManagement.Domain.Interfaces.Infras;

namespace StaffManagement.Domain.Models;

public abstract class SXResult<TResult, TDto> : ISXResult<TResult, TDto>
    where TResult : class
    where TDto : class
{
    public SXResult(TResult value)
    {
        Value = value;
    }

    public TResult Value { get; }
    public abstract TDto View(params object[] args);
}

public abstract class SXResults<TResult, TDto> : ISXResults<TResult, TDto>
    where TResult : class
    where TDto : class
{

    public SXResults(ISXGetObjectResult<TResult> result, int pageIndex, int pageSize)
    {
        Value = result.Items == null ? null : [.. result.Items];
        PageIndex = pageIndex;
        PageSize = pageSize;
        TotalItem = result.TotalItem;
        TotalPage = result.TotalPage;
    }

    //public SXResults(int pageIndex, int pageSize, int totalItem, int totalPage, IQueryable<TResult> value)
    //{
    //    Value = value == null ? null : [.. value];
    //    PageIndex = pageIndex;
    //    PageSize = pageSize;
    //    TotalItem = totalItem;
    //    TotalPage = totalPage;
    //}

    public IReadOnlyCollection<TResult> Value { get; }
    public int PageIndex { get; }
    public int PageSize { get; }
    public int TotalItem { get; }
    public int TotalPage { get; }
    public abstract IReadOnlyCollection<TDto> View(params object[] args);
}