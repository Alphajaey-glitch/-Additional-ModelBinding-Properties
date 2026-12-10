using System.ComponentModel.DataAnnotations;

namespace ModelValidationsExample.CustomValidators
{
    public class MinimumYearValidationAttribute : ValidationAttribute
    {
        public int MinimumYear { get; set; }
        public string DefaulErrorMessage { get; set; } = "Year should not be less than {0}";
        public MinimumYearValidationAttribute()
        {
            MinimumYear = 2000;
        }
        public MinimumYearValidationAttribute(int minimumYear)
        {
            MinimumYear = minimumYear;
        }
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if(value != null)
            {
                bool success = DateTime.TryParse(value.ToString(), out DateTime date);

                if(date.Year <= MinimumYear)
                {
                    return new ValidationResult(string.Format(ErrorMessage ?? DefaulErrorMessage, MinimumYear));
                }
                else
                {
                    return ValidationResult.Success;
                }
            }
            return null; 
        }
    }
}
