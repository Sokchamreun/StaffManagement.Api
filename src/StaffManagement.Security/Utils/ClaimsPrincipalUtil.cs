using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace StaffManagement.Security.Utils;

public static class ClaimsPrincipalUtil
{
    //public static string GetClaim(this ClaimsPrincipal identity, string claimType)
    //{
    //    return identity?.Claims.FirstOrDefault(x => x.Type == claimType)?.Value;
    //}

    public static T GetClaim<T>(this IHttpContextAccessor identity, string claimType)
    {
        return identity == null || identity.HttpContext == null || identity.HttpContext.User == null
            ? default
            : identity.HttpContext.User.GetClaim<T>(claimType);
    }

    public static T GetClaim<T>(this ClaimsPrincipal identity, string claimType) //where T : struct
    {
        string value = identity?.Claims.FirstOrDefault(x => x.Type == claimType)?.Value;

        if (value != null)
        {
            if (typeof(T) == typeof(Guid))
            {
                _ = Guid.TryParse(value, out Guid guidResult);
                return (T)(object)guidResult;
            }
            else if (typeof(T).IsEnum)
            {
                Enum.TryParse(typeof(T), value, true, out var enumResult);
                return (T)enumResult;
            }
            else
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
        }
        else
        {
            return default;
        }
    }

    //public static Guid GetClaimAsGuid(this ClaimsPrincipal identity, string claimType)
    //{
    //    var claim = GetClaimAsString(identity, claimType);
    //    if (string.IsNullOrEmpty(claim) == false)
    //    {
    //        Guid.TryParse(claim, out var result);
    //        return result;
    //    }
    //    else
    //    {
    //        return Guid.Empty;
    //    }
    //}

    //public static string GetClaimAsString(this ClaimsPrincipal identity, string claimType)
    //{
    //    return identity?.Claims.FirstOrDefault(x => x.Type == claimType)?.Value;
    //}
}
