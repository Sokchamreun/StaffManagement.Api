using StaffManagement.Domain.Attributes;
using StaffManagement.Domain.Interfaces.Infras;
using StaffManagement.Domain.ViewModels;

namespace StaffManagement.Domain.Models;
[SXDisplayProperty(", ", nameof(PageIndex), nameof(PageSize), nameof(TotalPage))]
public class SXPaginationResult<TEntity> : SXDisplayViewModel, ISXPaginationResult<TEntity> where TEntity : class
{
    public SXPaginationResult(ISXPagination<TEntity> result)
    {
        PageIndex = result.PageIndex;
        PageSize = result.PageSize;
        TotalItem = result.TotalItem;
        TotalPage = result.TotalPage;
        Items = result.Items;
    }

    public int PageIndex { get; }

    public int PageSize { get; }

    public int TotalItem { get; }

    public int TotalPage { get; }

    public IReadOnlyCollection<TEntity> Items { get; }

    public bool HasPreviousPage => PageIndex > 1;

    public bool HasNextPage => PageIndex <= TotalPage;
}
