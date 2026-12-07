namespace ZamanDar.Application.Features.Comments.Queries.GetAll.Dtos;

public sealed record CommentDto
{
    public int Id { get; init; }

    public int TaskId { get; init; }

    public int AuthorId { get; init; }

    public string Body { get; init; } = string.Empty;

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset UpdatedAt { get; init; }
}
