namespace ZamanDar.Application.Features.Comments.Commands.Update.Dtos;

public sealed record UpdateCommentDto
{
    public required string Body { get; init; }
}
