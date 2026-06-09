using SmartForm.Core.Entities;
using SmartForm.Core.Enums;
using SmartForm.Infrastructure.Services;

namespace SmartForm.Tests;

public class FormValidationServiceTests
{
    [Fact]
    public void ValidateField_RequiredEmpty_ReturnsError()
    {
        var field = new FormElement
        {
            FieldKey = "taxId",
            Label = "Tax ID",
            IsRequired = true,
            InputType = InputControlType.Text
        };

        var errors = FormValidationManager.ValidateField(field, "");

        Assert.Single(errors);
        Assert.Contains("required", errors[0], StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ValidateField_RegexMismatch_ReturnsError()
    {
        var field = new FormElement
        {
            FieldKey = "taxId",
            Label = "Tax ID",
            ValidationRulesJson = """{"regex":"^[A-Z0-9\\-]+$","regexMessage":"Invalid format"}"""
        };

        var errors = FormValidationManager.ValidateField(field, "bad value!");

        Assert.Single(errors);
        Assert.Equal("Invalid format", errors[0]);
    }

    [Fact]
    public void ValidateField_DropdownInvalidOption_ReturnsError()
    {
        var field = new FormElement
        {
            FieldKey = "providerType",
            Label = "Provider Type",
            InputType = InputControlType.Dropdown,
            Options = new List<FieldOption>
            {
                new() { Value = "PAR", Label = "PAR" },
                new() { Value = "Non PAR", Label = "Non PAR" }
            }
        };

        var errors = FormValidationManager.ValidateField(field, "Unknown");

        Assert.Single(errors);
    }
}
