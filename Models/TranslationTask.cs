using System.Text.Json.Serialization;

namespace NexusHub.Models;

public class TranslationTask
{
    public int Id { get; set; }
    public string SourceLanguage { get; set; } = string.Empty;
    public string TargetLanguage { get; set; } = string.Empty;
    public string SourceContent { get; set; } = string.Empty;
    public string? TranslatedText { get; set; }
    public TranslationTaskStatus Status { get; set; } = TranslationTaskStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ProjectId { get; set; }

    [JsonIgnore]
    public TranslationProject Project { get; set; } = null!;

}

public enum TranslationTaskStatus
{
    Pending,
    InProgress,
    Done,
    Rejected
}
