namespace ZamanDar.Application.Features.Attachments.Commands.Delete;

public sealed record DeleteAttachmentCommand : IRequest<bool>
{
    public required int Id { get; init; }
}
