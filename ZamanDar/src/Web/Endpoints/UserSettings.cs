using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.UserSettings.Commands.Create;
using ZamanDar.Application.Features.UserSettings.Commands.Create.Dtos;
using ZamanDar.Application.Features.UserSettings.Commands.Delete;
using ZamanDar.Application.Features.UserSettings.Commands.Update;
using ZamanDar.Application.Features.UserSettings.Commands.Update.Dtos;
using ZamanDar.Application.Features.UserSettings.Queries.GetAll;
using ZamanDar.Application.Features.UserSettings.Queries.GetAll.Dtos;

namespace ZamanDar.Web.Endpoints;

public class UserSettings : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateUserSettings).RequireAuthorization();
        groupBuilder.MapGet(GetAllUserSettings).RequireAuthorization();
        groupBuilder.MapPut(UpdateUserSettings, "").RequireAuthorization();
        groupBuilder.MapDelete(DeleteUserSettings, "").RequireAuthorization();
    }

    [EndpointSummary("Create user settings")]
    public static async Task<Results<Created<int>, UnauthorizedHttpResult>> CreateUserSettings(
        CreateUserSettingsDto request,
        IUser user,
        ISender sender,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var userId))
        {
            return TypedResults.Unauthorized();
        }

        var id = await sender.Send(
            new CreateUserSettingsCommand
            {
                UserId = userId,
                DefaultView = request.DefaultView,
                WeekStart = request.WeekStart,
                Theme = request.Theme,
                NotificationsEnabled = request.NotificationsEnabled,
            },
            cancellationToken);

        return TypedResults.Created($"/api/UserSettings/{id}", id);
    }

    [EndpointSummary("Get all user settings")]
    public static async Task<Ok<List<UserSettingsDto>>> GetAllUserSettings(
        ISender sender,
        CancellationToken cancellationToken)
    {
        var settings = await sender.Send(new GetAllUserSettingsQuery(), cancellationToken);

        return TypedResults.Ok(settings);
    }

    [EndpointSummary("Update user settings")]
    public static async Task<Results<NoContent, UnauthorizedHttpResult>> UpdateUserSettings(
        UpdateUserSettingsDto request,
        IUser user,
        ISender sender,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var userId))
        {
            return TypedResults.Unauthorized();
        }

        await sender.Send(
            new UpdateUserSettingsCommand
            {
                UserId = userId,
                DefaultView = request.DefaultView,
                WeekStart = request.WeekStart,
                Theme = request.Theme,
                NotificationsEnabled = request.NotificationsEnabled,
            },
            cancellationToken);

        return TypedResults.NoContent();
    }

    [EndpointSummary("Delete user settings")]
    public static async Task<Results<NoContent, UnauthorizedHttpResult>> DeleteUserSettings(
        IUser user,
        ISender sender,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var userId))
        {
            return TypedResults.Unauthorized();
        }

        await sender.Send(new DeleteUserSettingsCommand { UserId = userId }, cancellationToken);

        return TypedResults.NoContent();
    }
}
