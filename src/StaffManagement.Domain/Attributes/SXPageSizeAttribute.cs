using System.ComponentModel.DataAnnotations;

namespace StaffManagement.Domain.Attributes;

public class SXPageSizeAttribute : ValidationAttribute
{
    private readonly int[] allowedValues = [15, 25, 50, 100];

    public SXPageSizeAttribute()
    {
        ErrorMessage = $"PageSize must be one of the following values: {string.Join(", ", allowedValues)}.";
    }

    public SXPageSizeAttribute(params int[] allowedValues)
    {
        this.allowedValues = allowedValues;
        ErrorMessage = $"PageSize must be one of the following values: {string.Join(", ", allowedValues)}.";
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        bool isValid = value is int intValue && allowedValues.Contains(intValue);
        if (isValid == false)
        {
            return new ValidationResult("PageIndex must be greater than 0.", new[] { validationContext.MemberName });
        }

        return ValidationResult.Success;
    }

    //public override bool IsValid(object value)
    //{
    //    if (value is int intValue)
    //    {
    //        return allowedValues.Contains(intValue);
    //    }

    //    return false;
    //}
}
