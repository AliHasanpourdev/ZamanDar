using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Features.TaskTags.Commands.Create;
using ZamanDar.Application.Features.TaskTags.Commands.Create.Dtos;

namespace ZamanDar.Web.Endpoints;

public class TaskTags : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateTaskTag).RequireAuthorization();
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
}
