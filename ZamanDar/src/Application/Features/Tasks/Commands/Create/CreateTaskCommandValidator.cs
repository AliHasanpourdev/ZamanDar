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
        RuleFor(x => x.MinutesBeforeDue)
            .Must((request, minutes) => request.RemindAt is null &&
                Domain.Entities.Reminder.RelativeTime(request.DueAt, minutes!.Value) is not null)
            .When(x => x.MinutesBeforeDue.HasValue)
            .WithMessage("A relative reminder needs a deadline and cannot have a fixed reminder time.");
    }
}
