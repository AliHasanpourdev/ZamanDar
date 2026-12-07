using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Tags.Commands.Create;
using ZamanDar.Application.Features.Tags.Commands.Create.Dtos;

namespace ZamanDar.Web.Endpoints;

public class Tags : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateTag).RequireAuthorization();
    }

    [EndpointSummary("Create a tag")]
    public static async Task<Results<Created<int>, UnauthorizedHttpResult>> CreateTag(
        CreateTagDto request,
        IUser user,
        ISender sender,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var userId))
        {
            return TypedResults.Unauthorized();
        }

        var id = await sender.Send(
            new CreateTagCommand
            {
                UserId = userId,
                Name = request.Name,
                Color = request.Color,
            },
            cancellationToken);

        return TypedResults.Created($"/api/Tags/{id}", id);
    }
}
