using StaffManagement.Domain.Attributes;
using StaffManagement.Domain.Interfaces.Infras;
using StaffManagement.Domain.ViewModels;

namespace StaffManagement.Domain.Models;

[SXDisplayProperty(", ", nameof(PageIndex), nameof(PageSize), nameof(TotalPage))]
public class SXPagination<TEntity> : SXDisplayViewModel, ISXPagination<TEntity> where TEntity : class
{
    public SXPagination(IEnumerable<TEntity> entities)
    {
        Items = [.. entities];
    }

    public SXPagination(int pageIndex, int pageSize, int totalItem, int totalPage, IEnumerable<TEntity> entities)
    {
        PageIndex = pageIndex;
        PageSize = pageSize;
        TotalItem = totalItem;
        TotalPage = totalPage;
        Items = [.. entities];
    }   

    public int PageIndex { get; }

    public int PageSize { get; }

    public int TotalItem { get; }

    public int TotalPage { get; }

    public IReadOnlyCollection<TEntity> Items { get; }
}
