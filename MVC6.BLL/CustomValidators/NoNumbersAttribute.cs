using System.ComponentModel.DataAnnotations;

namespace MVC6.BLL.CustomValidators
{
    public class NoNumbersAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is string stringValue && !string.IsNullOrEmpty(stringValue))
            {
                if (stringValue.Any(char.IsDigit))
                {
                    return new ValidationResult("Course name cannot contain numbers");
                }
            }

            return ValidationResult.Success;
        }
    }
}