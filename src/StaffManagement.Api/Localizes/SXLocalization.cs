using Microsoft.Extensions.Localization;
using StaffManagement.Domain.Localizes;
using StaffManagement.Api;

namespace StaffManagement.Api.Localizes;

public class SXLocalization : ISXLocalization
{
    readonly IStringLocalizer<Localization> localizer;

    public SXLocalization(IStringLocalizer<Localization> localizer)
    {
        this.localizer = localizer;
    }

    public string this[string key, params object[] args] => localizer[key, args];
}
