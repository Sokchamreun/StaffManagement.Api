using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace StaffManagement.Security.Attributes;

public class SXAuthorizeAttribute : AuthorizeAttribute, IAuthorizationFilter
{
    private readonly string claimType;
    private readonly string[] claimValues;
    private readonly string scheme = "AuthenticationScheme";

    public SXAuthorizeAttribute()
    {
        AuthenticationSchemes = scheme;
    }

    public SXAuthorizeAttribute(string type, string[] values)
    {
        claimType = type;
        claimValues = values;
        AuthenticationSchemes = scheme;
    }
    public SXAuthorizeAttribute(string schemes, string type, string[] values)
    {
        claimType = type;
        claimValues = values;
        AuthenticationSchemes = schemes;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {

        if (string.IsNullOrEmpty(claimType))
        {
            return;
            //throw new ArgumentNullException(claimType);
        }

        var httpContext = context.HttpContext;
        var user = httpContext.User;

        if (!claimValues.Any(claimValue => user?.HasClaim(claimType, claimValue) == true))
        {
            context.Result = new ForbidResult();
        }
    }
}
