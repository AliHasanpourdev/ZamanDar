using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Features.TaskTags.Commands.Create;
using ZamanDar.Application.Features.TaskTags.Commands.Create.Dtos;
using ZamanDar.Application.Features.TaskTags.Commands.Delete;

namespace ZamanDar.Web.Endpoints;

public class TaskTags : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateTaskTag).RequireAuthorization();
        groupBuilder.MapDelete(DeleteTaskTag, "{taskId:int}/{tagId:int}").RequireAuthorization();
    }

    [EndpointSummary("Create a task tag")]
    public static async Task<Created<bool>> CreateTaskTag(
        CreateTaskTagDto request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(
            new CreateTaskTagCommand
            {
                TaskId = request.TaskId,
                TagId = request.TagId,
            },
            cancellationToken);

        return TypedResults.Created($"/api/TaskTags/{request.TaskId}/{request.TagId}", true);
    }

    [EndpointSummary("Delete a task tag")]
    public static async Task<NoContent> DeleteTaskTag(
        int taskId,
        int tagId,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(
            new DeleteTaskTagCommand
            {
                TaskId = taskId,
                TagId = tagId,
            },
            cancellationToken);

        return TypedResults.NoContent();
    }
}
