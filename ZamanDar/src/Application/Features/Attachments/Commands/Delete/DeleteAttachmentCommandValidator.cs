namespace ZamanDar.Application.Features.Attachments.Commands.Delete;

public sealed class DeleteAttachmentCommandValidator : AbstractValidator<DeleteAttachmentCommand>
{
    public DeleteAttachmentCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
