using TaskStatus = ZamanDar.Domain.Enums.TaskStatus;

namespace ZamanDar.Application.Features.Tasks.Commands.Update.Dtos;

public sealed record UpdateTaskDto
{
    public required string Title { get; init; }

    public string? Description { get; init; }

    public int? AssigneeId { get; init; }

    public int? ParentTaskId { get; init; }

    public TaskStatus Status { get; init; } = TaskStatus.Todo;

    public short Priority { get; init; } = 2;

    public DateTimeOffset? DueAt { get; init; }

    public DateTimeOffset? StartAt { get; init; }

    public string? RecurrenceRule { get; init; }
}
