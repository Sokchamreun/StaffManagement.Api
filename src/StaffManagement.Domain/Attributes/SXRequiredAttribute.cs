using System.ComponentModel.DataAnnotations;

namespace StaffManagement.Domain.Attributes;

public class SXRequiredAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        bool isSuccess;
        if (value == null)
        {
            isSuccess = false;
        }
        else
        {
            var type = value.GetType();
            if (type == typeof(string))
            {
                isSuccess = string.IsNullOrEmpty(value.ToString()) == false;
            }
            else if (type.IsArray)
            {
                isSuccess = value is Array array && array.Length > 0;
            }
            else if (typeof(System.Collections.IEnumerable).IsAssignableFrom(type))
            {
                isSuccess = value is System.Collections.IEnumerable collection && collection.Cast<object>().Any();
            }
            else
            {
                var defaultValue = Activator.CreateInstance(type);
                isSuccess = value.Equals(defaultValue) == false;
            }
        }

        if (isSuccess == true)
        {
            return ValidationResult.Success;
        }
        else
        {
            return new ValidationResult("Value is required");
        }
    }
}
