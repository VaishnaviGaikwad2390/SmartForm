using SmartForm.Core.Enums;

namespace SmartForm.Core.Entities;

public class FormElement
{
    public int Id { get; set; }
    public int FormDefinitionId { get; set; }
    public string FieldKey { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public InputControlType InputType { get; set; }
    public bool IsRequired { get; set; }
    public string? DefaultValue { get; set; }
    public int DisplayOrder { get; set; }
    public int ColumnSpan { get; set; } = 1;
    public string? SectionTitle { get; set; }
    public string? Placeholder { get; set; }
    public string? ValidationRulesJson { get; set; }

    public DynamicForm FormDefinition { get; set; } = null!;
    public ICollection<FieldOption> Options { get; set; } = new List<FieldOption>();
}
