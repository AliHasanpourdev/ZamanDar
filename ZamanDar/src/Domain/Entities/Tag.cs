namespace ZamanDar.Domain.Entities;

/// <summary>
/// Maps to the <c>tags</c> table. Tag names are unique per user.
/// </summary>
public class Tag : BaseEntity
{
    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Hex color in the form #RRGGBB.</summary>
    public string? Color { get; set; }

    public IList<TaskTag> Tasks { get; private set; } = new List<TaskTag>();
}
