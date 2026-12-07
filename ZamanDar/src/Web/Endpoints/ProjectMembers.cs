using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Features.ProjectMembers.Commands.Create;
using ZamanDar.Application.Features.ProjectMembers.Commands.Create.Dtos;
using ZamanDar.Application.Features.ProjectMembers.Commands.Delete;

namespace ZamanDar.Web.Endpoints;

public class ProjectMembers : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateProjectMember).RequireAuthorization();
        groupBuilder.MapDelete(DeleteProjectMember, "{projectId:int}/{userId:int}").RequireAuthorization();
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

    [EndpointSummary("Delete a project member")]
    public static async Task<NoContent> DeleteProjectMember(
        int projectId,
        int userId,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(
            new DeleteProjectMemberCommand
            {
                ProjectId = projectId,
                UserId = userId,
            },
            cancellationToken);

        return TypedResults.NoContent();
    }
}
