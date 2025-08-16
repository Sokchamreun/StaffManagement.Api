using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace StaffManagement.Api.Controllers;

[ApiController]
[Route("api/version")]
public class VersionController : ControllerBase
{
    [HttpGet("v{version:apiVersion}")]
    [ApiVersion("1.0")]
    public IActionResult Get()
    {
        return Ok("Hello World");
    }

    [HttpGet("v{version:apiVersion}")]
    [ApiVersion("2.0")]
    public IActionResult GetV2()
    {
        return Ok("Hello World V2");
    }
}
