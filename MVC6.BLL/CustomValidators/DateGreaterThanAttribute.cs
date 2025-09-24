using System.ComponentModel.DataAnnotations;

namespace MVC6.BLL.CustomValidators
{
    public class DateGreaterThanAttribute : ValidationAttribute
    {
        private readonly string comparisonProbertyName;
        public DateGreaterThanAttribute(string comparisonProbertyName)
        {
            this.comparisonProbertyName = comparisonProbertyName;

        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var currentProertyValue = (DateTime?)value;

            var comparisonProberty = validationContext.ObjectType.GetProperty(comparisonProbertyName);

            if (comparisonProberty == null) return new ValidationResult($"Unkown Proberty: {comparisonProbertyName}");

            var comparisonProertyValue = (DateTime?)comparisonProberty.GetValue(validationContext.ObjectInstance);

            if (currentProertyValue != null && comparisonProertyValue != null && currentProertyValue <= comparisonProertyValue)
            {
                return new ValidationResult(ErrorMessage ?? $"{validationContext.MemberName} must be greater than {comparisonProbertyName} ");
            }

            return ValidationResult.Success;
        }
    }
}
