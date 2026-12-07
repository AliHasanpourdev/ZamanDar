using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Features.ProjectMembers.Commands.Create;
using ZamanDar.Application.Features.ProjectMembers.Commands.Create.Dtos;

namespace ZamanDar.Web.Endpoints;

public class ProjectMembers : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateProjectMember).RequireAuthorization();
    }

    [EndpointSummary("Create a project member")]
    public static async Task<Created<bool>> CreateProjectMember(
        CreateProjectMemberDto request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(
            new CreateProjectMemberCommand
            {
                ProjectId = request.ProjectId,
                UserId = request.UserId,
                Role = request.Role,
            },
            cancellationToken);

        return TypedResults.Created($"/api/ProjectMembers/{request.ProjectId}/{request.UserId}", true);
    }
}
