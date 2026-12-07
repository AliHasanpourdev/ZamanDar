namespace ZamanDar.Application.Features.Tasks.Commands.Create;

public sealed class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator()
    {
        RuleFor(x => x.ProjectId).GreaterThan(0);
        RuleFor(x => x.CreatorId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(255);
        RuleFor(x => x.AssigneeId).GreaterThan(0).When(x => x.AssigneeId.HasValue);
        RuleFor(x => x.ParentTaskId).GreaterThan(0).When(x => x.ParentTaskId.HasValue);
        RuleFor(x => x.Priority).InclusiveBetween((short)1, (short)4);
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.RecurrenceRule).MaximumLength(255);
    }
}
