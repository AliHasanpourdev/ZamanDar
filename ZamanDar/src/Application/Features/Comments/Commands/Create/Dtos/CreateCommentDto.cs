namespace ZamanDar.Application.Features.Comments.Commands.Create.Dtos;

public sealed record CreateCommentDto
{
    public required int TaskId { get; init; }

    public required string Body { get; init; }
}
