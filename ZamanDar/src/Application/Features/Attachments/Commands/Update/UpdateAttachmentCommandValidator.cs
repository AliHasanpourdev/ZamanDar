namespace ZamanDar.Application.Features.Attachments.Commands.Update;

public sealed class UpdateAttachmentCommandValidator : AbstractValidator<UpdateAttachmentCommand>
{
    public UpdateAttachmentCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.FileUrl).NotEmpty();
        RuleFor(x => x.MimeType).MaximumLength(100);
        RuleFor(x => x.SizeBytes).GreaterThanOrEqualTo(0).When(x => x.SizeBytes.HasValue);
    }
}
