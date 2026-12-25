using System.ComponentModel.DataAnnotations;
using Hara.API.Models;

namespace Hara.API.Validation;

/// <summary>
/// Ensures a list of mood tags is non-empty, has no duplicates and only
/// contains values defined in <see cref="MoodType"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class MoodTagsAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var members = validationContext.MemberName is { } name ? new[] { name } : null;

        if (value is not IEnumerable<string> tags)
        {
            return new ValidationResult("At least one mood tag is required", members);
        }

        var list = tags.ToList();
        if (list.Count == 0)
        {
            return new ValidationResult("At least one mood tag is required", members);
        }

        var allowedNames = Enum.GetNames<MoodType>();
        var invalid = list.Where(t => !allowedNames.Contains(t)).ToList();
        if (invalid.Count > 0)
        {
            var allowed = string.Join(", ", allowedNames);
            return new ValidationResult($"Unknown mood tag(s): {string.Join(", ", invalid)}. Allowed: {allowed}", members);
        }

        if (list.Distinct().Count() != list.Count)
        {
            return new ValidationResult("Mood tags must not contain duplicates", members);
        }

        return ValidationResult.Success;
    }
}
