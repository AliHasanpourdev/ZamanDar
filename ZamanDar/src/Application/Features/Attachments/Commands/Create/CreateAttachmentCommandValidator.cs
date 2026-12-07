namespace ZamanDar.Application.Features.Attachments.Commands.Create;

public sealed class CreateAttachmentCommandValidator : AbstractValidator<CreateAttachmentCommand>
{
    public CreateAttachmentCommandValidator()
    {
        RuleFor(x => x.TaskId).GreaterThan(0);
        RuleFor(x => x.UploadedBy).GreaterThan(0);
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.FileUrl).NotEmpty();
        RuleFor(x => x.MimeType).MaximumLength(100);
        RuleFor(x => x.SizeBytes).GreaterThanOrEqualTo(0).When(x => x.SizeBytes.HasValue);
    }
}
