using ZamanDar.Domain.Enums;

namespace ZamanDar.Application.Features.Reminders.Commands.Create;

public sealed record CreateReminderCommand : IRequest<int>
{
    public required int TaskId { get; init; }

    public required DateTimeOffset RemindAt { get; init; }

    public ReminderChannel Channel { get; init; } = ReminderChannel.Push;
}
