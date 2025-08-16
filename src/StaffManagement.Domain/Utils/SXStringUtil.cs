using StaffManagement.Domain.Extensions;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;

namespace StaffManagement.Domain.Utils;

public class SXStringUtil
{
    public static string NormalizeText(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        // Replace all whitespace characters with a single space
        var cleaned = Regex.Replace(input, @"\s+", " ");

        // Trim and handle zero-width spaces
        cleaned = cleaned.Trim()
            .Replace("\u200B", "")  // Zero-width space
            .Replace("\uFEFF", ""); // Zero-width no-break space

        return cleaned;
    }
    public static string GetBuilder(char separator, params object[] args)
    {
        if (args == null || args.Length == 0)
        {
            return string.Empty;
        }

        var items = SXExtension.RemoveNullOrDefault(args);

        var result = new StringBuilder();
        foreach (var item in items)
        {
            if (item is IEnumerable enumerable and not string)
            {
                var value = GetBuilder(separator, [.. enumerable]);
                result.Append(separator).Append(value);
            }
            else
            {
                result.Append(separator).Append(item);
            }
        }

        return result.ToString().TrimStart(separator);
    }

    public static string GetBuilder(params object[] args)
    {
        if (args == null || args.Length == 0)
        {
            return string.Empty;
        }

        var items = SXExtension.RemoveNullOrDefault(args);

        var result = new StringBuilder();
        foreach (var item in items)
        {
            if (item is IEnumerable enumerable and not string)
            {
                result.Append(GetBuilder(enumerable));
            }
            else
            {
                result.Append(item);
            }
        }

        return result.ToString();
    }
}
