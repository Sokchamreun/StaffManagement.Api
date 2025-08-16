using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StaffManagement.Api.Loggers;
using StaffManagement.Domain.Constants;
using StaffManagement.Domain.Exceptions;
using StaffManagement.Domain.Interfaces.Security;
using StaffManagement.Domain.Localizes;
using StaffManagement.Domain.Models;
using StaffManagement.Domain.Utils;

namespace StaffManagement.Api.Handlers;

public class SXExceptionFilter : IExceptionFilter
{
    readonly ISXSecuritySystem securitySystem;
    readonly ISXLocalization localizer;

    public SXExceptionFilter(ISXSecuritySystem securitySystem,
        ISXLocalization localizer)
    {
        this.securitySystem = securitySystem;
        this.localizer = localizer;
    }

    public void OnException(ExceptionContext context)
    {
        var ex = context.Exception;

        if (ex is null)
        {
            return;
        }

        string logMessage = ex.Message;
        string code = string.Empty;
        string message;
        int statusCode;

        if (ex is SXException sxException)
        {
            message = sxException.Message;
            statusCode = sxException.StatusCode;
        }
        else
        {
            code = LocalizationConstant.INTERNAL_SERVER_ERROR_500;
            message = localizer[code];
            statusCode = StatusCodes.Status500InternalServerError;
        }

        var model = new SXResultModel<object>()
        {
            Code = code,
            Message = message
        };

        context.Result = new ObjectResult(model)
        {
            StatusCode = statusCode
        };

        var url = context.HttpContext.Request.Path.Value;
        var query = context.HttpContext.Request.QueryString.Value;
        var method = context.HttpContext.Request.Method;
        var controller = context.ActionDescriptor?.DisplayName;
        var username = securitySystem?.Username ?? "Anonymous";
        var messageCode = string.IsNullOrEmpty(code) ? null : $"({code}) ";

        var dict = new Dictionary<string, string>
        {
            {"ENDPOINT", $"{method} {url}{query}"},
            {"CONTROLLER", controller },
            {"USERNAME", username },
            {"MESSAGE", $"{messageCode}{logMessage}" },
        };

        var requestInfo = SXRequestUtil.GetInfo(dict);

        SXLogger.Instance.Error(requestInfo, ex);

        context.ExceptionHandled = true;
    }
}
