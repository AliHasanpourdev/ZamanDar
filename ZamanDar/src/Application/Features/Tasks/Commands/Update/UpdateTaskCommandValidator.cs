namespace ZamanDar.Application.Features.Tasks.Commands.Update;

public sealed class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(255);
        RuleFor(x => x.AssigneeId).GreaterThan(0).When(x => x.AssigneeId.HasValue);
        RuleFor(x => x.ParentTaskId).GreaterThan(0).When(x => x.ParentTaskId.HasValue);
        RuleFor(x => x.Priority).InclusiveBetween((short)1, (short)4);
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.RecurrenceRule).MaximumLength(255);
    }
}
