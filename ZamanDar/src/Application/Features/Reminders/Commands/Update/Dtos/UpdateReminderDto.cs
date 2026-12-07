using ZamanDar.Domain.Enums;

namespace ZamanDar.Application.Features.Reminders.Commands.Update.Dtos;

public sealed record UpdateReminderDto
{
    public required DateTimeOffset RemindAt { get; init; }

    public ReminderChannel Channel { get; init; } = ReminderChannel.Push;
}
