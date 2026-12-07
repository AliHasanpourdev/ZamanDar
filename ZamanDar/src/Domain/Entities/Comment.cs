namespace ZamanDar.Domain.Entities;

/// <summary>
/// Maps to the <c>comments</c> table.
/// </summary>
public class Comment : BaseEntity
{
    public int TaskId { get; set; }

    public int AuthorId { get; set; }

    public string Body { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Task Task { get; set; } = null!;
}
