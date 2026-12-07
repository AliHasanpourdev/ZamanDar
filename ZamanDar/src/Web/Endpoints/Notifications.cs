using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Features.Notifications.Commands.Create;
using ZamanDar.Application.Features.Notifications.Commands.Create.Dtos;
using ZamanDar.Application.Features.Notifications.Commands.Delete;
using ZamanDar.Application.Features.Notifications.Commands.Update;
using ZamanDar.Application.Features.Notifications.Commands.Update.Dtos;
using ZamanDar.Application.Features.Notifications.Queries.GetAll;
using ZamanDar.Application.Features.Notifications.Queries.GetAll.Dtos;

namespace ZamanDar.Web.Endpoints;

public class Notifications : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateNotification).RequireAuthorization();
        groupBuilder.MapGet(GetAllNotifications).RequireAuthorization();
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

    [EndpointSummary("Get all notifications")]
    public static async Task<Ok<List<NotificationDto>>> GetAllNotifications(
        ISender sender,
        CancellationToken cancellationToken)
    {
        var notifications = await sender.Send(new GetAllNotificationsQuery(), cancellationToken);

        return TypedResults.Ok(notifications);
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
