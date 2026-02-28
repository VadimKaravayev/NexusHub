namespace NexusHub.Models;

public class TranslationProject
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string SourceLanguage { get; set; } = string.Empty;
    public string TargetLanguage { get; set; } = string.Empty;
    public ProjectStatus Status { get; set; } = ProjectStatus.Draft;
    public DateTime? Deadline { get; set; }
    public string? ClientName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TranslationTask> Tasks { get; set; } = [];
}

public enum ProjectStatus
{
    Draft,
    InProgress,
    UnderReview,
    Completed
}
