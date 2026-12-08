namespace ZamanDar.Domain.Entities;

public sealed class TaskDependency
{
    public int TaskId { get; set; }
    public int PrerequisiteId { get; set; }
    public Task Task { get; set; } = null!;
    public Task Prerequisite { get; set; } = null!;
}
