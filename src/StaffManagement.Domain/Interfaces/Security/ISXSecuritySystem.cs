namespace StaffManagement.Domain.Interfaces.Security;

public interface ISXSecuritySystem
{
    Guid OrganizationId { get; }
    Guid DepartmentId { get; }
    Guid UserId { get; }
    string Username { get; }
    string Email { get; }
    string PhoneNumber { get; }
    bool IsAuthenticated { get; }
    bool IsSystemUser { get; }
}
