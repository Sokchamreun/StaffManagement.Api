using StaffManagement.Domain.Interfaces.Infras;

namespace StaffManagement.Domain.Models;

public class SXGetObjectResult<TEntity> : ISXGetObjectResult<TEntity> where TEntity : class
{
    public SXGetObjectResult(int totalItem, int totalPage, bool isPaged, IQueryable<TEntity> items)
    {
        TotalItem = totalItem;
        TotalPage = totalPage;
        IsPaged = isPaged;
        Items = items;
    }

    public int TotalItem { get; }
    public int TotalPage { get; }
    public bool IsPaged { get; }
    public IQueryable<TEntity> Items { get; }
}
