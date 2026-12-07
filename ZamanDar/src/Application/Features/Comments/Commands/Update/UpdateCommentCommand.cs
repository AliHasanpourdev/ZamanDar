namespace ZamanDar.Application.Features.Comments.Commands.Update;

public sealed record UpdateCommentCommand : IRequest<bool>
{
    public required int Id { get; init; }

    public required string Body { get; init; }
}
