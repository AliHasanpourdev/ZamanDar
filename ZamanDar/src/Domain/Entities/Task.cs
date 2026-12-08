namespace ZamanDar.Domain.Entities;

/// <summary>
/// Maps to the <c>tasks</c> table. Tasks nest through <see cref="ParentTaskId"/> (self-reference).
/// </summary>
/// <remarks>
/// The class is intentionally named after the table. Inside this namespace <c>Task</c> resolves to
/// this entity; use a using-alias elsewhere when <see cref="System.Threading.Tasks.Task"/> is needed.
/// </remarks>
public class Task : BaseEntity
{
    public int ProjectId { get; set; }

    public int CreatorId { get; set; }

    public int? AssigneeId { get; set; }

    public int? ParentTaskId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Color { get; set; }

    public TaskStatus Status { get; set; } = TaskStatus.Todo;

    /// <summary>1 (highest) to 4 (lowest).</summary>
    public short Priority { get; set; } = 2;

    public DateTimeOffset? DueAt { get; set; }

    public DateTimeOffset? StartAt { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    public int SortOrder { get; set; }

    /// <summary>iCalendar RRULE, e.g. <c>FREQ=WEEKLY</c>. Null for one-off tasks.</summary>
    public string? RecurrenceRule { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Project Project { get; set; } = null!;

    public Task? ParentTask { get; set; }

    public IList<Task> Subtasks { get; private set; } = new List<Task>();

    public IList<TaskDependency> Dependencies { get; private set; } = new List<TaskDependency>();

    public IList<TaskTag> Tags { get; private set; } = new List<TaskTag>();

    public IList<Reminder> Reminders { get; private set; } = new List<Reminder>();

    public IList<Comment> Comments { get; private set; } = new List<Comment>();

    public IList<Attachment> Attachments { get; private set; } = new List<Attachment>();
}
