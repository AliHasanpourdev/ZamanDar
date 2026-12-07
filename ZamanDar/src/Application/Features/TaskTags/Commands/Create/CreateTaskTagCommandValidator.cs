namespace ZamanDar.Application.Features.TaskTags.Commands.Create;

public sealed class CreateTaskTagCommandValidator : AbstractValidator<CreateTaskTagCommand>
{
    public CreateTaskTagCommandValidator()
    {
        RuleFor(x => x.TaskId).GreaterThan(0);
        RuleFor(x => x.TagId).GreaterThan(0);
    }
}
