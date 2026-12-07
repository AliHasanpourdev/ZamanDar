using ZamanDar.Domain.Enums;

namespace ZamanDar.Application.Features.Reminders.Commands.Update;

public sealed record UpdateReminderCommand : IRequest<bool>
{
    public required int Id { get; init; }

    public required DateTimeOffset RemindAt { get; init; }

    public ReminderChannel Channel { get; init; } = ReminderChannel.Push;
}
