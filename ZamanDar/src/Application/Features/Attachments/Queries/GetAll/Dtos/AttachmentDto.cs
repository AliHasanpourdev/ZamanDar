namespace ZamanDar.Application.Features.Attachments.Queries.GetAll.Dtos;

public sealed record AttachmentDto
{
    public int Id { get; init; }

    public int TaskId { get; init; }

    public int UploadedBy { get; init; }

    public string FileName { get; init; } = string.Empty;

    public string FileUrl { get; init; } = string.Empty;

    public string? MimeType { get; init; }

    public long? SizeBytes { get; init; }

    public DateTimeOffset CreatedAt { get; init; }
}
