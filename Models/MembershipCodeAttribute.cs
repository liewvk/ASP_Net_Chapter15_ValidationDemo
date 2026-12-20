using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ValidationDemo.Models;

public class MembershipCodeAttribute
    : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value, ValidationContext context)
    {
        if (value is null ||
            value is string s &&
            string.IsNullOrWhiteSpace(s))
            return ValidationResult.Success;

        if (value is string code &&
            Regex.IsMatch(code, @"\AMEM-[0-9]{4}\z"))
            return ValidationResult.Success;

        return new ValidationResult(
            "Use MEM- followed by four digits.");
    }
}

