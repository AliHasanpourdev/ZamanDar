namespace ZamanDar.Application.Features.Reminders.Commands.Delete;

public sealed class DeleteReminderCommandValidator : AbstractValidator<DeleteReminderCommand>
{
    public DeleteReminderCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
