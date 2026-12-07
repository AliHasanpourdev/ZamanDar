namespace ZamanDar.Application.Features.Attachments.Commands.Update.Dtos;

public sealed record UpdateAttachmentDto
{
    public required string FileName { get; init; }

    public required string FileUrl { get; init; }

    public string? MimeType { get; init; }

    public long? SizeBytes { get; init; }
}
