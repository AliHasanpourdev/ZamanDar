using ZamanDar.Domain.Enums;

namespace ZamanDar.Application.Features.Reminders.Queries.GetAll.Dtos;

public sealed record ReminderDto
{
    public int Id { get; init; }

    public int TaskId { get; init; }

    public DateTimeOffset RemindAt { get; init; }

    public ReminderChannel Channel { get; init; }

    public bool IsSent { get; init; }

    public DateTimeOffset? SentAt { get; init; }
}
