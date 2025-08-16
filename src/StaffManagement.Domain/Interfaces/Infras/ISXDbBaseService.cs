using StaffManagement.Domain.Interfaces.Security;

namespace StaffManagement.Domain.Interfaces.Infras;

public interface ISXDbBaseService : IDisposable
{
    ISXSecuritySystem SecuritySystem { get; }
}
