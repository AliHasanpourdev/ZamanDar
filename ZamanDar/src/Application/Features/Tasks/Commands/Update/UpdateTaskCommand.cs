using TaskStatus = ZamanDar.Domain.Enums.TaskStatus;

namespace ZamanDar.Application.Features.Tasks.Commands.Update;

public sealed record UpdateTaskCommand : IRequest<bool>
{
    public required int Id { get; init; }

    public required string Title { get; init; }

    public string? Description { get; init; }

    public string? Color { get; init; }

    public bool UpdateAppearanceAndReminder { get; init; }

    public DateTimeOffset? RemindAt { get; init; }
    public int? MinutesBeforeDue { get; init; }

    public int? AssigneeId { get; init; }

    public int? ParentTaskId { get; init; }

    public TaskStatus Status { get; init; } = TaskStatus.Todo;

    public short Priority { get; init; } = 2;

    public DateTimeOffset? DueAt { get; init; }

    public DateTimeOffset? StartAt { get; init; }

    public string? RecurrenceRule { get; init; }
}
