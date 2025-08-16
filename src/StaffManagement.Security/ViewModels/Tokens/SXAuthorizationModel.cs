using System.Security.Claims;

namespace StaffManagement.Security.ViewModels.Tokens;
public class SXExchangeTokenModel
{
    public SXExchangeTokenModel(ClaimsPrincipal claimsPrincipal)
    {
        AuthenticationScheme = "AuthenticationScheme";
        ClaimsPrincipal = claimsPrincipal;
    }

    public SXExchangeTokenModel(string authenticationScheme, ClaimsPrincipal claimsPrincipal)
    {
        AuthenticationScheme = authenticationScheme;
        ClaimsPrincipal = claimsPrincipal;
    }
    
    public string AuthenticationScheme { get; }
    public ClaimsPrincipal ClaimsPrincipal { get; }
}

public class SXLogoutResultModel
{
    public SXLogoutResultModel(string redirectUri)
    {
        AuthenticationScheme = "AuthenticationScheme";
        RedirectUri = redirectUri;
    }

    public SXLogoutResultModel(string scheme, string redirectUri)
    {
        AuthenticationScheme = scheme;
        RedirectUri = redirectUri;
    }

    public string AuthenticationScheme { get; }
    public string RedirectUri { get; }
}
