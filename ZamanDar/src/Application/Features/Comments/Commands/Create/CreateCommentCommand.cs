namespace ZamanDar.Application.Features.Comments.Commands.Create;

public sealed record CreateCommentCommand : IRequest<int>
{
    public required int TaskId { get; init; }

    public required int AuthorId { get; init; }

    public required string Body { get; init; }
}
