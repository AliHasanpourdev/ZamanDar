using TaskStatus = ZamanDar.Domain.Enums.TaskStatus;

namespace ZamanDar.Application.Features.Tasks.Queries.GetAll.Dtos;

public sealed record TaskDto
{
    public int Id { get; init; }

    public int ProjectId { get; init; }

    public int CreatorId { get; init; }

    public int? AssigneeId { get; init; }

    public int? ParentTaskId { get; init; }

    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    public string? Color { get; init; }

    public DateTimeOffset? RemindAt { get; init; }
    public int? MinutesBeforeDue { get; init; }

    public TaskStatus Status { get; init; }

    public short Priority { get; init; }

    public DateTimeOffset? DueAt { get; init; }

    public DateTimeOffset? StartAt { get; init; }

    public DateTimeOffset? CompletedAt { get; init; }

    public int SortOrder { get; init; }

    public string? RecurrenceRule { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset UpdatedAt { get; init; }
}
