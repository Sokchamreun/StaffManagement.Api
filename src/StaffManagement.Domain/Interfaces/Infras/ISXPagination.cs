namespace StaffManagement.Domain.Interfaces.Infras;

public interface ISXPagination<TEntity> where TEntity : class
{
    int PageIndex { get; }
    int PageSize { get; }
    int TotalItem { get; }
    int TotalPage { get; }
    IReadOnlyCollection<TEntity> Items { get; }
}

public interface ISXPaginationResult<TEntity> : ISXPagination<TEntity> where TEntity : class
{
    public bool HasPreviousPage { get; }
    public bool HasNextPage { get; }
}
