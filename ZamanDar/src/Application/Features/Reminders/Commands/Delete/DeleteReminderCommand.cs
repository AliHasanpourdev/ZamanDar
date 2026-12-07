namespace ZamanDar.Application.Features.Reminders.Commands.Delete;

public sealed record DeleteReminderCommand : IRequest<bool>
{
    public required int Id { get; init; }
}
