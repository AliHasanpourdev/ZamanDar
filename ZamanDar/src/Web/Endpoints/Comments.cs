using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Comments.Commands.Create;
using ZamanDar.Application.Features.Comments.Commands.Create.Dtos;

namespace ZamanDar.Web.Endpoints;

public class Comments : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateComment).RequireAuthorization();
    }

    [EndpointSummary("Create a comment")]
    public static async Task<Results<Created<int>, UnauthorizedHttpResult>> CreateComment(
        CreateCommentDto request,
        IUser user,
        ISender sender,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var authorId))
        {
            return TypedResults.Unauthorized();
        }

        var id = await sender.Send(
            new CreateCommentCommand
            {
                TaskId = request.TaskId,
                AuthorId = authorId,
                Body = request.Body,
            },
            cancellationToken);

        return TypedResults.Created($"/api/Comments/{id}", id);
    }
}
