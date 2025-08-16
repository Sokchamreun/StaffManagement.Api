using System.ComponentModel.DataAnnotations;

namespace StaffManagement.Domain.Attributes;

public class SXPageIndexValidationAttribute : ValidationAttribute
{
    public override bool IsValid(object value)
    {
        return value is int pageIndex && pageIndex > 0;
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is int pageIndex && pageIndex <= 0)
        {
            return new ValidationResult("PageIndex must be greater than 0.", new[] { validationContext.MemberName });
        }

        return ValidationResult.Success;
    }
}
