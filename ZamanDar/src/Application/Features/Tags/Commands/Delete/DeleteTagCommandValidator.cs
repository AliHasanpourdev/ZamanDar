namespace ZamanDar.Application.Features.Tags.Commands.Delete;

public sealed class DeleteTagCommandValidator : AbstractValidator<DeleteTagCommand>
{
    public DeleteTagCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
