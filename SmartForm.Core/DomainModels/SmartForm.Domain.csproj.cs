namespace SmartForm.Core.Entities;

public class DynamicForm
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayTitle { get; set; } = string.Empty;
    public int Version { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<FormElement> Fields { get; set; } = new List<FormElement>();
    public ICollection<SubmissionRecord> Submissions { get; set; } = new List<SubmissionRecord>();
}
