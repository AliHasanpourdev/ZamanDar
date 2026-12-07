namespace ZamanDar.Application.Features.Reminders.Commands.Update;

public sealed class UpdateReminderCommandValidator : AbstractValidator<UpdateReminderCommand>
{
    public UpdateReminderCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.RemindAt).NotEqual(default(DateTimeOffset));
        RuleFor(x => x.Channel).IsInEnum();
    }
}
