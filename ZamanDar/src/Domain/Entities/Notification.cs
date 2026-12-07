namespace ZamanDar.Domain.Entities;

/// <summary>
/// Maps to the <c>notifications</c> table.
/// </summary>
public class Notification : BaseEntity
{
    public int UserId { get; set; }

    public string Type { get; set; } = string.Empty;

    /// <summary>Raw JSON document (jsonb column).</summary>
    public string? Payload { get; set; }

    public bool IsRead { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
