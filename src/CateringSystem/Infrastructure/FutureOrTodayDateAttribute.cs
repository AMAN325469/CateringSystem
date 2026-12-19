using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CateringSystem.Infrastructure;

/// <summary>
/// Validates that a DateOnly value is today or in the future (server and client).
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class FutureOrTodayDateAttribute : ValidationAttribute, IClientModelValidator
{
    public FutureOrTodayDateAttribute()
        : base("Event date must be today or a future date.")
    {
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is DateOnly date)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (date < today)
            {
                string[]? memberNames = validationContext.MemberName is not null
                    ? [validationContext.MemberName]
                    : null;
                return new ValidationResult(ErrorMessage, memberNames);
            }
            return ValidationResult.Success;
        }

        return new ValidationResult("Invalid date format.");
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        context.Attributes["data-val"] = "true";
        context.Attributes["data-val-futureortoday"] = ErrorMessage ?? "Event date must be today or a future date.";
        context.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");
    }
}
