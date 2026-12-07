using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Comments.Commands.Create;
using ZamanDar.Application.Features.Comments.Commands.Create.Dtos;
using ZamanDar.Application.Features.Comments.Commands.Delete;
using ZamanDar.Application.Features.Comments.Commands.Update;
using ZamanDar.Application.Features.Comments.Commands.Update.Dtos;

namespace ZamanDar.Web.Endpoints;

public class Comments : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateComment).RequireAuthorization();
        groupBuilder.MapPut(UpdateComment, "{id:int}").RequireAuthorization();
        groupBuilder.MapDelete(DeleteComment, "{id:int}").RequireAuthorization();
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

    [EndpointSummary("Update a comment")]
    public static async Task<NoContent> UpdateComment(
        int id,
        UpdateCommentDto request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(
            new UpdateCommentCommand
            {
                Id = id,
                Body = request.Body,
            },
            cancellationToken);

        return TypedResults.NoContent();
    }

    [EndpointSummary("Delete a comment")]
    public static async Task<NoContent> DeleteComment(
        int id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteCommentCommand { Id = id }, cancellationToken);

        return TypedResults.NoContent();
    }
}
