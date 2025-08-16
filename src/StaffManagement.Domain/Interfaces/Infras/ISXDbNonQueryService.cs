namespace StaffManagement.Domain.Interfaces.Infras;

public interface ISXDbNonQueryService : ISXDbBaseService
{
    TEntity CreateObject<TEntity>();
    Task SaveChangeAsync<TEntity>(TEntity entity);
    Task DeleteAsync<TEntity>(TEntity entity);
}
