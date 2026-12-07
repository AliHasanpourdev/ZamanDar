using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Tasks.Commands.Create;
using ZamanDar.Application.Features.Tasks.Commands.Create.Dtos;

namespace ZamanDar.Web.Endpoints;

public class Tasks : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateTask).RequireAuthorization();
    }

    [EndpointSummary("Create a task")]
    public static async Task<Results<Created<int>, UnauthorizedHttpResult>> CreateTask(
        CreateTaskDto request,
        IUser user,
        ISender sender,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var creatorId))
        {
            return TypedResults.Unauthorized();
        }

        var id = await sender.Send(
            new CreateTaskCommand
            {
                ProjectId = request.ProjectId,
                CreatorId = creatorId,
                Title = request.Title,
                Description = request.Description,
                AssigneeId = request.AssigneeId,
                ParentTaskId = request.ParentTaskId,
                Status = request.Status,
                Priority = request.Priority,
                DueAt = request.DueAt,
                StartAt = request.StartAt,
                RecurrenceRule = request.RecurrenceRule,
            },
            cancellationToken);

        return TypedResults.Created($"/api/Tasks/{id}", id);
    }
}
