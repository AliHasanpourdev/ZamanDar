using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Features.TaskTags.Commands.Create;
using ZamanDar.Application.Features.TaskTags.Commands.Create.Dtos;
using ZamanDar.Application.Features.TaskTags.Commands.Delete;
using ZamanDar.Application.Features.TaskTags.Queries.GetAll;
using ZamanDar.Application.Features.TaskTags.Queries.GetAll.Dtos;

namespace ZamanDar.Web.Endpoints;

public class TaskTags : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateTaskTag).RequireAuthorization();
        groupBuilder.MapGet(GetAllTaskTags).RequireAuthorization();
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

    [EndpointSummary("Get all task tags")]
    public static async Task<Ok<List<TaskTagDto>>> GetAllTaskTags(
        ISender sender,
        CancellationToken cancellationToken)
    {
        var taskTags = await sender.Send(new GetAllTaskTagsQuery(), cancellationToken);

        return TypedResults.Ok(taskTags);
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
