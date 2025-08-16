using System.Text;

namespace StaffManagement.Domain.Utils;
public class SXRequestUtil
{
    public static string GetInfo(Dictionary<string, string> keyValuePairs)
    {
        if (keyValuePairs == null || keyValuePairs.Count == 0)
        {
            return string.Empty;
        }
        else
        {
            var sb = new StringBuilder();
            foreach (var kvp in keyValuePairs)
            {
                if (string.IsNullOrEmpty(kvp.Key) || string.IsNullOrEmpty(kvp.Value))
                {
                    continue; // Skip empty keys or values
                }

                sb.Append(kvp.Key).Append(": ").Append(kvp.Value).Append(Environment.NewLine);
            }

            return sb.ToString().TrimEnd(Environment.NewLine.ToCharArray());
        }
    }
}
