using System.Text.Json;
using System.Text.RegularExpressions;
using SmartForm.Core.DTOs;
using SmartForm.Core.Entities;
using SmartForm.Core.Enums;
using SmartForm.Core.Models;

namespace SmartForm.Infrastructure.Services;

public static class FormValidationManager
{
    public static Dictionary<string, string[]> ValidateSubmission(
        IReadOnlyList<FormElement> fields,
        Dictionary<string, object?> values)
    {
        var errors = new Dictionary<string, List<string>>();

        foreach (var field in fields)
        {
            values.TryGetValue(field.FieldKey, out var rawValue);
            var value = rawValue?.ToString()?.Trim() ?? string.Empty;
            var fieldErrors = ValidateField(field, value);

            if (fieldErrors.Count > 0)
                errors[field.FieldKey] = fieldErrors;
        }

        return errors.ToDictionary(k => k.Key, v => v.Value.ToArray());
    }

    public static List<string> ValidateField(FormElement field, string value)
    {
        var errors = new List<string>();
        var rules = ParseRules(field);

        if ((field.IsRequired || rules?.Required == true) && string.IsNullOrWhiteSpace(value))
        {
            errors.Add($"{field.Label} is required.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(value))
            return errors;

        if (rules?.MaxLength is int maxLen && value.Length > maxLen)
            errors.Add($"{field.Label} must be at most {maxLen} characters.");

        if (rules?.MinLength is int minLen && value.Length < minLen)
            errors.Add($"{field.Label} must be at least {minLen} characters.");

        if (rules?.Numeric == true || field.InputType == InputControlType.Number)
        {
            if (!decimal.TryParse(value, out _))
                errors.Add($"{field.Label} must be a valid number.");
        }

        if (!string.IsNullOrWhiteSpace(rules?.Regex))
        {
            try
            {
                if (!Regex.IsMatch(value, rules.Regex))
                    errors.Add(rules.RegexMessage ?? $"{field.Label} format is invalid.");
            }
            catch
            {
                errors.Add($"{field.Label} has an invalid validation pattern.");
            }
        }

        if (field.InputType == InputControlType.Dropdown && field.Options.Count > 0)
        {
            var allowed = field.Options.Select(o => o.Value).ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (!allowed.Contains(value))
                errors.Add($"{field.Label} has an invalid selection.");
        }

        return errors;
    }

    public static ValidationRulesDto? MapRules(FormElement field)
    {
        var rules = ParseRules(field);
        if (rules == null && !field.IsRequired)
            return null;

        return new ValidationRulesDto
        {
            Required = field.IsRequired || rules?.Required == true,
            MaxLength = rules?.MaxLength,
            MinLength = rules?.MinLength,
            Numeric = rules?.Numeric == true || field.InputType == InputControlType.Number,
            Regex = rules?.Regex,
            RegexMessage = rules?.RegexMessage,
            Min = rules?.Min,
            Max = rules?.Max
        };
    }

    private static ValidationRules? ParseRules(FormElement field)
    {
        if (string.IsNullOrWhiteSpace(field.ValidationRulesJson))
            return field.IsRequired ? new ValidationRules { Required = true } : null;

        try
        {
            return JsonSerializer.Deserialize<ValidationRules>(field.ValidationRulesJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch
        {
            return null;
        }
    }
}
