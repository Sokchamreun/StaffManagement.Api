using System.ComponentModel.DataAnnotations;
using StaffManagement.Domain.Interfaces.Requests;
using StaffManagement.Domain.Utils;

namespace StaffManagement.Domain.ViewModels;

public class SXPayload : ISXPayload
{
}

public class SXGetPayload : SXPayload, ISXGetPayload, IValidatableObject
{
    public int PageIndex { get; set; } = SXPaginationUtil.DefaultPageIndex;

    public int PageSize { get; set; } = SXPaginationUtil.DefaultPageSize;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PageIndex <= 0)
        {
            PageIndex = SXPaginationUtil.DefaultPageIndex;
            PageSize = SXPaginationUtil.DefaultPageSize;
            //yield return new ValidationResult("PageIndex must be greater than 0.", new[] { nameof(PageIndex) });
        }

        var validPageSizes = SXPaginationUtil.PageSizes;
        if (validPageSizes.Contains(PageSize) == false)
        {
            PageIndex = SXPaginationUtil.DefaultPageIndex;
            PageSize = SXPaginationUtil.DefaultPageSize;
            //yield return new ValidationResult("PageSize must be one of the following values: 15, 25, 50.", new[] { nameof(PageSize) });
        }

        return [];
    }
}
