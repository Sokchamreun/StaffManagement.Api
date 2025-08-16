namespace StaffManagement.Domain.Interfaces.Security;

public interface ISXPermissionKey
{
    string Code { get; }
    string Description { get; }
    string DescriptionEn { get; }
}
