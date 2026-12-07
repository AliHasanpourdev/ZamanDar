namespace ZamanDar.Application.Features.Reminders.Commands.Create;

public sealed class CreateReminderCommandValidator : AbstractValidator<CreateReminderCommand>
{
    public CreateReminderCommandValidator()
    {
        RuleFor(x => x.TaskId).GreaterThan(0);
        RuleFor(x => x.RemindAt).NotEqual(default(DateTimeOffset));
        RuleFor(x => x.Channel).IsInEnum();
    }
}
