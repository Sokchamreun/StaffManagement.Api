using System.Globalization;

namespace StaffManagement.Domain.Utils;
public class SXLocalizeUtil
{
    public const string EnglishCulture = "en-US";
    public const string CambodiaCulture = "km-KH";
    //public const string ChinaCulture = "zh-CN";

    public static List<CultureInfo> SupportCultures =
    [
        new CultureInfo(CambodiaCulture),
        new CultureInfo(EnglishCulture),
        //new CultureInfo(ChinaCulture),
    ];
}
