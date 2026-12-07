namespace ZamanDar.Application.Features.Attachments.Commands.Create;

public sealed record CreateAttachmentCommand : IRequest<int>
{
    public required int TaskId { get; init; }

    public required int UploadedBy { get; init; }

    public required string FileName { get; init; }

    public required string FileUrl { get; init; }

    public string? MimeType { get; init; }

    public long? SizeBytes { get; init; }
}
