namespace ZamanDar.Application.Features.Tags.Commands.Update;

public sealed class UpdateTagCommandValidator : AbstractValidator<UpdateTagCommand>
{
    public UpdateTagCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Color)
            .Matches("^#[0-9A-Fa-f]{6}$")
            .When(x => x.Color is not null)
            .WithMessage("'{PropertyName}' must be a hex color in the form #RRGGBB.");
    }
}
