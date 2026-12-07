namespace ZamanDar.Domain.Entities;

/// <summary>
/// Maps to the <c>attachments</c> table.
/// </summary>
public class Attachment : BaseEntity
{
    public int TaskId { get; set; }

    public int UploadedBy { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FileUrl { get; set; } = string.Empty;

    public string? MimeType { get; set; }

    public long? SizeBytes { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public Task Task { get; set; } = null!;
}
