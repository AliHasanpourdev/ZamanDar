using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Features.Notifications.Commands.Create;
using ZamanDar.Application.Features.Notifications.Commands.Create.Dtos;
using ZamanDar.Application.Features.Notifications.Commands.Delete;
using ZamanDar.Application.Features.Notifications.Commands.Update;
using ZamanDar.Application.Features.Notifications.Commands.Update.Dtos;

namespace ZamanDar.Web.Endpoints;

public class Notifications : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateNotification).RequireAuthorization();
        groupBuilder.MapPut(UpdateNotification, "{id:int}").RequireAuthorization();
        groupBuilder.MapDelete(DeleteNotification, "{id:int}").RequireAuthorization();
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

    [EndpointSummary("Update a notification")]
    public static async Task<NoContent> UpdateNotification(
        int id,
        UpdateNotificationDto request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(
            new UpdateNotificationCommand
            {
                Id = id,
                Type = request.Type,
                Payload = request.Payload,
                IsRead = request.IsRead,
            },
            cancellationToken);

        return TypedResults.NoContent();
    }

    [EndpointSummary("Delete a notification")]
    public static async Task<NoContent> DeleteNotification(
        int id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteNotificationCommand { Id = id }, cancellationToken);

        return TypedResults.NoContent();
    }
}
