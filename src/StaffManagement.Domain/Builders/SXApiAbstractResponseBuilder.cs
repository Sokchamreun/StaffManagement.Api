using StaffManagement.Domain.Constants;
using StaffManagement.Domain.Localizes;
using StaffManagement.Domain.Models;

namespace StaffManagement.Domain.Builders;

public abstract class SXApiAbstractResponseBuilder<TDto, TResponse>
    where TDto : class
    where TResponse : ISXResultBaseModel<TDto>, new()
{
    protected readonly ISXLocalize localizer;
    protected readonly TResponse response;

    protected SXApiAbstractResponseBuilder(ISXLocalize localizer)
    {
        this.localizer = localizer;
        response = new TResponse();
    }

    public virtual TResponse Build()
    {
        if (string.IsNullOrEmpty(response.Code))
        {
            response.Code = LocalizationConstant.SUCCESS_200;
            response.Message = localizer[response.Code];
        }

        return response;
    }

    public virtual TResponse BuildOk()
        => SetCode(LocalizationConstant.SUCCESS_200)
            .SetMessage(localizer[LocalizationConstant.SUCCESS_200])
            .Build();

    public virtual TResponse BuildNoContent()
        => SetCode(LocalizationConstant.NO_CONTENT_204)
            .SetMessage(localizer[LocalizationConstant.NO_CONTENT_204])
            .Build();

    public virtual TResponse BuildBadRequest()
        => SetCode(LocalizationConstant.BAD_REQUEST_400)
            .SetMessage(localizer[LocalizationConstant.BAD_REQUEST_400])
            .Build();

    public virtual TResponse BuildError(string code)
        => SetCode(code)
            .SetMessage(localizer[code])
            .Build();

    public virtual SXApiAbstractResponseBuilder<TDto, TResponse> SetCode(string code)
    {
        response.Code = code;
        return this;
    }

    public virtual SXApiAbstractResponseBuilder<TDto, TResponse> SetMessage(string message)
    {
        response.Message = message;
        return this;
    }
}
