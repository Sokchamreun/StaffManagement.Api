namespace StaffManagement.Domain.Interfaces.Infras;

public interface ISXDbService : ISXDbQueryService, ISXDbNonQueryService
{
    void CommitChange();
}
