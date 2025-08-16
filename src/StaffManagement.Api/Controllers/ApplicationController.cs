using System.Reflection;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using StaffManagement.Domain.Constants;
using StaffManagement.Domain.Utils;
using StaffManagement.Api;

namespace StaffManagement.Api.Controllers;

[ApiController]
[Route("api/application")]
public class ApplicationController : ControllerBase
{
    private readonly IStringLocalizer<Localization> localizer;
    public ApplicationController(IStringLocalizer<Localization> localizer)
    {
        this.localizer = localizer;
    }

    [HttpGet]
    public IActionResult Get()
    {
        Dictionary<string, string> supportLange = [];
        foreach (var item in SXLocalizeUtil.SupportCultures)
        {
            supportLange.Add(item.Name, item.NativeName);
        }

        var rqf = Request.HttpContext.Features.Get<IRequestCultureFeature>();
        return Ok(new
        {
            SupportEndpoitVersion = true,
            CurrentLaguage = rqf?.RequestCulture.Culture?.NativeName,
            SupportLanguages = supportLange,
            Version = Assembly.GetEntryAssembly()?.GetName().Version?.ToString(),
            Message = localizer[LocalizationConstant.SUCCESS_200].ToString()
        });
    }
}