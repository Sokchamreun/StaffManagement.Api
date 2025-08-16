using Microsoft.Extensions.Configuration;

namespace StaffManagement.Infrastructure.Extensions;

public static class ConfigurationExtension
{
    public static T GetValue<T>(this IConfiguration configuration, string key, T defaultValue = default)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var value = configuration[key];

        if (string.IsNullOrEmpty(value))
        {
            return defaultValue;
        }

        try
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }
        catch
        {
            return defaultValue;
        }
    }
}
