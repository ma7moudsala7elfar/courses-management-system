using System.ComponentModel.DataAnnotations;

namespace MVC6.BLL.CustomValidators
{
    public class FutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var currentPropertyValue = (DateTime?)value;

            if (currentPropertyValue != null && currentPropertyValue < DateTime.Now.Date)
            {
                return new ValidationResult(ErrorMessage ?? $"{validationContext.MemberName} must not be in the past");
            }

            return ValidationResult.Success;
        }
    }
}
