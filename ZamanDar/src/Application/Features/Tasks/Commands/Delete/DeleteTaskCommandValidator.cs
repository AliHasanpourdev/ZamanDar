namespace ZamanDar.Application.Features.Tasks.Commands.Delete;

public sealed class DeleteTaskCommandValidator : AbstractValidator<DeleteTaskCommand>
{
    public DeleteTaskCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
