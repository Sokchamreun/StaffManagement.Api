using StaffManagement.Domain.Localizes;
using StaffManagement.Domain.Models;

namespace StaffManagement.Domain.Builders;

public class SXApiResponseBuilder<TDto> : SXApiAbstractResponseBuilder<TDto, SXResultModel<TDto>> where TDto : class
{
    public SXApiResponseBuilder(ISXMessageCodeLocalization localizer) : base(localizer)
    {
    }

    public SXApiResponseBuilder(ISXMessageCodeLocalization localizer, TDto entity) : base(localizer)
    {
        SetData(entity);
    }

    public SXApiResponseBuilder<TDto> SetData(TDto entity)
    {
        response.Item = entity;
        return this;
    }
}
