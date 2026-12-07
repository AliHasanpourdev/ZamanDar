using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Projects.Commands.Create;
using ZamanDar.Application.Features.Projects.Commands.Create.Dtos;
using ZamanDar.Application.Features.Projects.Commands.Delete;
using ZamanDar.Application.Features.Projects.Commands.Update;
using ZamanDar.Application.Features.Projects.Commands.Update.Dtos;
using ZamanDar.Application.Features.Projects.Queries.GetAll;
using ZamanDar.Application.Features.Projects.Queries.GetAll.Dtos;

namespace ZamanDar.Web.Endpoints;

public class Projects : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateProject).RequireAuthorization();
        groupBuilder.MapGet(GetAllProjects).RequireAuthorization();
        groupBuilder.MapPut(UpdateProject, "{id:int}").RequireAuthorization();
        groupBuilder.MapDelete(DeleteProject, "{id:int}").RequireAuthorization();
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

    [EndpointSummary("Get all projects")]
    public static async Task<Ok<List<ProjectDto>>> GetAllProjects(
        ISender sender,
        CancellationToken cancellationToken)
    {
        var projects = await sender.Send(new GetAllProjectsQuery(), cancellationToken);

        return TypedResults.Ok(projects);
    }

    [EndpointSummary("Update a project")]
    public static async Task<NoContent> UpdateProject(
        int id,
        UpdateProjectDto request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(
            new UpdateProjectCommand
            {
                Id = id,
                Name = request.Name,
                Description = request.Description,
                Color = request.Color,
            },
            cancellationToken);

        return TypedResults.NoContent();
    }

    [EndpointSummary("Delete a project")]
    public static async Task<NoContent> DeleteProject(
        int id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteProjectCommand { Id = id }, cancellationToken);

        return TypedResults.NoContent();
    }
}
