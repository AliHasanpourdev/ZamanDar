using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Features.Reminders.Commands.Create;
using ZamanDar.Application.Features.Reminders.Commands.Create.Dtos;
using ZamanDar.Application.Features.Reminders.Commands.Delete;
using ZamanDar.Application.Features.Reminders.Commands.Update;
using ZamanDar.Application.Features.Reminders.Commands.Update.Dtos;

namespace ZamanDar.Web.Endpoints;

public class Reminders : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateReminder).RequireAuthorization();
        groupBuilder.MapPut(UpdateReminder, "{id:int}").RequireAuthorization();
        groupBuilder.MapDelete(DeleteReminder, "{id:int}").RequireAuthorization();
    }

    [EndpointSummary("Create a reminder")]
    public static async Task<Created<int>> CreateReminder(
        CreateReminderDto request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var id = await sender.Send(
            new CreateReminderCommand
            {
                TaskId = request.TaskId,
                RemindAt = request.RemindAt,
                Channel = request.Channel,
            },
            cancellationToken);

        return TypedResults.Created($"/api/Reminders/{id}", id);
    }

    [EndpointSummary("Update a reminder")]
    public static async Task<NoContent> UpdateReminder(
        int id,
        UpdateReminderDto request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(
            new UpdateReminderCommand
            {
                Id = id,
                RemindAt = request.RemindAt,
                Channel = request.Channel,
            },
            cancellationToken);

        return TypedResults.NoContent();
    }

    [EndpointSummary("Delete a reminder")]
    public static async Task<NoContent> DeleteReminder(
        int id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteReminderCommand { Id = id }, cancellationToken);

        return TypedResults.NoContent();
    }
}
