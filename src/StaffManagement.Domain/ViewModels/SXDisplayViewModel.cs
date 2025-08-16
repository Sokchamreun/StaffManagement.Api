using System.Reflection;
using StaffManagement.Domain.Attributes;
using StaffManagement.Domain.Extensions;

namespace StaffManagement.Domain.ViewModels;

public class SXDisplayViewModel
{
    public override string ToString()
    {
        var classAttribute = GetType().FindAttribute<SXDisplayPropertyAttribute>();
        if (classAttribute == null)
        {
            return base.ToString();
        }
        else
        {
            var properties = GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            List<string> source = [];
            foreach (string field in classAttribute.Fields)
            {
                var property = properties.FirstOrDefault(p => p.Name.Equals(field, StringComparison.OrdinalIgnoreCase));
                if (property != null)
                {
                    var value = property.GetValue(this, null)?.ToString();
                    if (string.IsNullOrEmpty(value) == false)
                    {
                        source.Add(value);
                    }
                }
            }

            var result = string.Join(classAttribute.Join, source)?.Trim();

            return result;
        }
    }
}
