using Microsoft.AspNetCore.Http;
using StaffManagement.Domain.Interfaces.Security;
using StaffManagement.Security.Constants;
using StaffManagement.Security.Utils;

namespace StaffManagement.Security.Services;

public class SXSecuritySystem(IHttpContextAccessor contextAccessor) : ISXSecuritySystem
{
    readonly IHttpContextAccessor contextAccessor = contextAccessor;

    public Guid OrganizationId => contextAccessor.GetClaim<Guid>(SecuritySystemConstant.OrganizationId);

    public Guid DepartmentId => contextAccessor.GetClaim<Guid>(SecuritySystemConstant.DepartmentId);

    public Guid UserId => contextAccessor.GetClaim<Guid>(SecuritySystemConstant.Subject);

    public string Username => contextAccessor.GetClaim<string>(SecuritySystemConstant.Name);

    public string Email => contextAccessor.GetClaim<string>(SecuritySystemConstant.Email);

    public string PhoneNumber => contextAccessor.GetClaim<string>(SecuritySystemConstant.PhoneNumber);

    public bool IsAuthenticated => contextAccessor.GetClaim<bool>(SecuritySystemConstant.IsAuthenticated);

    public bool IsSystemUser => contextAccessor.GetClaim<bool>(SecuritySystemConstant.IsSystemUser);
}
