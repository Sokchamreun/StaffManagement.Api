using StaffManagement.Domain.Interfaces.Infras;
using StaffManagement.Domain.Localizes;
using StaffManagement.Domain.Models;

namespace StaffManagement.Domain.Builders;

public class SXApiPageResponseBuilder<TDto> : 
    SXApiAbstractResponseBuilder<TDto, SXPageResultModel<TDto>> where TDto : class
{
    public SXApiPageResponseBuilder(ISXMessageCodeLocalization localizer) : base(localizer)
    {
    }

    public SXApiPageResponseBuilder(ISXMessageCodeLocalization localizer, IEnumerable<TDto> items) : base(localizer)
    {
        SetData(items);
    }

    public SXApiPageResponseBuilder(ISXMessageCodeLocalization localizer, IEnumerable<TDto> items,
        int pageIndex, int pageSize, int totalItem, int totalPage) : base(localizer)
    {
        SetData(items)
        .SetPageIndex(pageIndex)
        .SetPageSize(pageSize)
        .SetTotalPage(totalPage)
        .SetTotalItem(totalItem);
    }

    public SXApiPageResponseBuilder<TDto> SetPagination(int pageIndex, int pageSize, int totalItem, int totalPage) =>
        SetPageIndex(pageIndex)
        .SetPageSize(pageSize)
        .SetTotalItem(totalItem)
        .SetTotalPage(totalPage);

    public SXApiPageResponseBuilder<TDto> SetData(IEnumerable<TDto> items, ISXBaseResults payload) =>
        SetData(items)
        .SetPageIndex(payload.PageIndex)
        .SetPageSize(payload.PageSize)
        .SetTotalItem(payload.TotalItem)
        .SetTotalPage(payload.TotalPage);

    public SXApiPageResponseBuilder<TDto> SetData(IEnumerable<TDto> items)
    {
        response.Items = items;
        return this;
    }

    public SXApiPageResponseBuilder<TDto> SetPageIndex(int pageIndex)
    {
        response.PageIndex = pageIndex;
        return this;
    }

    public SXApiPageResponseBuilder<TDto> SetPageSize(int pageSize)
    {
        response.PageSize = pageSize;
        return this;
    }

    public SXApiPageResponseBuilder<TDto> SetTotalItem(int totalItem)
    {
        response.TotalItem = totalItem;
        return this;
    }

    public SXApiPageResponseBuilder<TDto> SetTotalPage(int totalPage)
    {
        response.TotalPage = totalPage;
        return this;
    }
}
