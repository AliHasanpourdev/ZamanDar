using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Features.Notifications.Commands.Create;
using ZamanDar.Application.Features.Notifications.Commands.Create.Dtos;

namespace ZamanDar.Web.Endpoints;

public class Notifications : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateNotification).RequireAuthorization();
    }

    [EndpointSummary("Create a notification")]
    public static async Task<Created<int>> CreateNotification(
        CreateNotificationDto request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var id = await sender.Send(
            new CreateNotificationCommand
            {
                UserId = request.UserId,
                Type = request.Type,
                Payload = request.Payload,
            },
            cancellationToken);

        return TypedResults.Created($"/api/Notifications/{id}", id);
    }
}
