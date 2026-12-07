namespace ZamanDar.Application.Features.Comments.Commands.Delete;

public sealed record DeleteCommentCommand : IRequest<bool>
{
    public required int Id { get; init; }
}
