namespace ZamanDar.Application.Features.TaskTags.Commands.Delete;

public sealed class DeleteTaskTagCommandValidator : AbstractValidator<DeleteTaskTagCommand>
{
    public DeleteTaskTagCommandValidator()
    {
        RuleFor(x => x.TaskId).GreaterThan(0);
        RuleFor(x => x.TagId).GreaterThan(0);
    }
}
