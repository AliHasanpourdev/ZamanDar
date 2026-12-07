namespace ZamanDar.Domain.Entities;

/// <summary>
/// Maps to the <c>activity_logs</c> table. The entity reference is polymorphic
/// (<see cref="EntityType"/> + <see cref="EntityId"/>) and therefore has no foreign key.
/// </summary>
public class ActivityLog : BaseEntity
{
    public int UserId { get; set; }

    /// <summary>One of: task, project, comment.</summary>
    public string EntityType { get; set; } = string.Empty;

    public int EntityId { get; set; }

    /// <summary>One of: create, update, delete, complete.</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Raw JSON document (jsonb column).</summary>
    public string? Metadata { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
