namespace ZamanDar.Domain.Entities;

/// <summary>
/// Maps to the <c>task_tags</c> join table (composite primary key <c>(task_id, tag_id)</c>).
/// </summary>
public class TaskTag
{
    public int TaskId { get; set; }

    public int TagId { get; set; }

    public Task Task { get; set; } = null!;

    public Tag Tag { get; set; } = null!;
}
