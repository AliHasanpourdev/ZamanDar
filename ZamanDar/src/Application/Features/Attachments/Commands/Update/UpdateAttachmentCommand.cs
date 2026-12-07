namespace ZamanDar.Application.Features.Attachments.Commands.Update;

public sealed record UpdateAttachmentCommand : IRequest<bool>
{
    public required int Id { get; init; }

    public required string FileName { get; init; }

    public required string FileUrl { get; init; }

    public string? MimeType { get; init; }

    public long? SizeBytes { get; init; }
}
