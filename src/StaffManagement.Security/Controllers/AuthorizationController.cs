using Microsoft.AspNetCore.Mvc;
using StaffManagement.Security.Services;

namespace StaffManagement.Security.Controllers;

public class AuthorizationController : Controller
{
    readonly ISXAuthorizationService authorizationService;

    public AuthorizationController(ISXAuthorizationService authorizationService)
    {
        this.authorizationService = authorizationService;
    }

    [HttpPost("~/api/token"), IgnoreAntiforgeryToken, Produces("application/json")]
    public Task<IActionResult> Exchange()
    {
        throw new NotImplementedException("Token exchange functionality is not implemented yet.");
    }

    [HttpPost("~/api/logout")]
    public Task<IActionResult> Logout()
    {
        throw new NotImplementedException("Logout functionality is not implemented yet.");
    }
}
