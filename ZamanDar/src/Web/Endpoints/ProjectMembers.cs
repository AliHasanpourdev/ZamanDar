using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Features.ProjectMembers.Commands.Create;
using ZamanDar.Application.Features.ProjectMembers.Commands.Create.Dtos;
using ZamanDar.Application.Features.ProjectMembers.Commands.Delete;
using ZamanDar.Application.Features.ProjectMembers.Commands.Update;
using ZamanDar.Application.Features.ProjectMembers.Commands.Update.Dtos;
using ZamanDar.Application.Features.ProjectMembers.Queries.GetAll;
using ZamanDar.Application.Features.ProjectMembers.Queries.GetAll.Dtos;

namespace ZamanDar.Web.Endpoints;

public class ProjectMembers : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateProjectMember).RequireAuthorization();
        groupBuilder.MapGet(GetAllProjectMembers).RequireAuthorization();
        groupBuilder.MapPut(UpdateProjectMember, "{projectId:int}/{userId:int}").RequireAuthorization();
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

    [EndpointSummary("Get all project members")]
    public static async Task<Ok<List<ProjectMemberDto>>> GetAllProjectMembers(
        ISender sender,
        CancellationToken cancellationToken)
    {
        var members = await sender.Send(new GetAllProjectMembersQuery(), cancellationToken);

        return TypedResults.Ok(members);
    }

    [EndpointSummary("Update a project member")]
    public static async Task<NoContent> UpdateProjectMember(
        int projectId,
        int userId,
        UpdateProjectMemberDto request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(
            new UpdateProjectMemberCommand
            {
                ProjectId = projectId,
                UserId = userId,
                Role = request.Role,
            },
            cancellationToken);

        return TypedResults.NoContent();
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
