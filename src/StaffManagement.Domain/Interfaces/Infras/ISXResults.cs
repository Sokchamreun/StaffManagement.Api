namespace StaffManagement.Domain.Interfaces.Infras;

public interface ISXGetObjectResult<TEntity> where TEntity : class
{
    int TotalItem { get; }
    int TotalPage { get; }
    bool IsPaged { get; }
    IQueryable<TEntity> Items { get; }
}