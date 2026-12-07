namespace ZamanDar.Domain.Entities;

/// <summary>
/// Maps to the <c>projects</c> table. The owner is a row in the users table (Identity's application user).
/// </summary>
public class Project : BaseEntity
{
    public int OwnerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>Hex color in the form #RRGGBB.</summary>
    public string? Color { get; set; }

    public bool IsArchived { get; set; }

    public int SortOrder { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public IList<ProjectMember> Members { get; private set; } = new List<ProjectMember>();

    public IList<Task> Tasks { get; private set; } = new List<Task>();
}
