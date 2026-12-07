using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Projects.Commands.Create;
using ZamanDar.Application.Features.Projects.Commands.Create.Dtos;

namespace ZamanDar.Web.Endpoints;

public class Projects : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateProject).RequireAuthorization();
    }

    [EndpointSummary("Create a project")]
    public static async Task<Results<Created<int>, UnauthorizedHttpResult>> CreateProject(
        CreateProjectDto request,
        IUser user,
        ISender sender,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var ownerId))
        {
            return TypedResults.Unauthorized();
        }

        var id = await sender.Send(
            new CreateProjectCommand
            {
                OwnerId = ownerId,
                Name = request.Name,
                Description = request.Description,
                Color = request.Color,
            },
            cancellationToken);

        return TypedResults.Created($"/api/Projects/{id}", id);
    }
}
