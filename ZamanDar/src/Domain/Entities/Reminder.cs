namespace ZamanDar.Domain.Entities;

/// <summary>
/// Maps to the <c>reminders</c> table.
/// </summary>
public class Reminder : BaseEntity
{
    public int TaskId { get; set; }

    public DateTimeOffset RemindAt { get; set; }

    public int? MinutesBeforeDue { get; set; }

    public static DateTimeOffset? RelativeTime(DateTimeOffset? dueAt, int minutes)
    {
        var offset = TimeSpan.FromMinutes(minutes);
        return minutes > 0 && dueAt is { } due && due.UtcDateTime.Ticks >= offset.Ticks
            ? due.ToUniversalTime() - offset : null;
    }

    public ReminderChannel Channel { get; set; } = ReminderChannel.Push;

    public bool IsSent { get; set; }

    public DateTimeOffset? SentAt { get; set; }

    public Task Task { get; set; } = null!;
}
