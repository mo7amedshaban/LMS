using System.ComponentModel.DataAnnotations;

namespace my_api.Validation;

public class AgeRangeAttribute:ValidationAttribute
{
    private const int MinAge = 12;
    private const int MaxAge = 22;
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || !int.TryParse(value.ToString(), out int age))
        {
            return new ValidationResult("The Age field must be a valid integer.");
        }
        if (age >= MinAge && age <= MaxAge)
        {
            return ValidationResult.Success;
        }
        else
        {
            return new ValidationResult("Age must be between 1 and 22.");
        }
    }
}