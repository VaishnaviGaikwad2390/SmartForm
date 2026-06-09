namespace SmartForm.Core.Entities;

public class SubmissionRecord
{
    public int Id { get; set; }
    public int FormDefinitionId { get; set; }
    public string SubmittedDataJson { get; set; } = "{}";
    public string? SubmittedBy { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public bool IsValid { get; set; }

    public DynamicForm FormDefinition { get; set; } = null!;
}
