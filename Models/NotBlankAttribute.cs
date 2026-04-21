using System.ComponentModel.DataAnnotations;

namespace Apr_21_2.Models;

public class NotBlankAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is string text && !string.IsNullOrWhiteSpace(text);
    }
}
