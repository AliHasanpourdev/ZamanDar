using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.ActivityLog.Commands.Create;
using ZamanDar.Application.Features.ActivityLog.Commands.Create.Dtos;

namespace ZamanDar.Web.Endpoints;

public class ActivityLogs : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateActivityLog).RequireAuthorization();
    }

    [EndpointSummary("Create an activity log entry")]
    [EndpointDescription("Records that the current user performed an action on a task, project or comment and returns the id of the created entry.")]
    public static async Task<Results<Created<int>, UnauthorizedHttpResult>> CreateActivityLog(
        CreateActivityLogDto request,
        IUser user,
        ISender sender,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var userId))
        {
            return TypedResults.Unauthorized();
        }

        var id = await sender.Send(
            new CreateActivityLogCommand
            {
                UserId = userId,
                EntityType = request.EntityType,
                EntityId = request.EntityId,
                Action = request.Action,
                Metadata = request.Metadata,
            },
            cancellationToken);

        return TypedResults.Created($"/api/ActivityLogs/{id}", id);
    }
}
