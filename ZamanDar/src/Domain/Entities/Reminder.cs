namespace ZamanDar.Domain.Entities;

/// <summary>
/// Maps to the <c>reminders</c> table.
/// </summary>
public class Reminder : BaseEntity
{
    public int TaskId { get; set; }

    public DateTimeOffset RemindAt { get; set; }

    public ReminderChannel Channel { get; set; } = ReminderChannel.Push;

    public bool IsSent { get; set; }

    public DateTimeOffset? SentAt { get; set; }

    public Task Task { get; set; } = null!;
}
