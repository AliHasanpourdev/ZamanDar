using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Tags.Commands.Create;
using ZamanDar.Application.Features.Tags.Commands.Create.Dtos;
using ZamanDar.Application.Features.Tags.Commands.Delete;
using ZamanDar.Application.Features.Tags.Commands.Update;
using ZamanDar.Application.Features.Tags.Commands.Update.Dtos;
using ZamanDar.Application.Features.Tags.Queries.GetAll;
using ZamanDar.Application.Features.Tags.Queries.GetAll.Dtos;

namespace ZamanDar.Web.Endpoints;

public class Tags : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateTag).RequireAuthorization();
        groupBuilder.MapGet(GetAllTags).RequireAuthorization();
        groupBuilder.MapPut(UpdateTag, "{id:int}").RequireAuthorization();
        groupBuilder.MapDelete(DeleteTag, "{id:int}").RequireAuthorization();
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

    [EndpointSummary("Get all tags")]
    public static async Task<Ok<List<TagDto>>> GetAllTags(
        ISender sender,
        CancellationToken cancellationToken)
    {
        var tags = await sender.Send(new GetAllTagsQuery(), cancellationToken);

        return TypedResults.Ok(tags);
    }

    [EndpointSummary("Update a tag")]
    public static async Task<NoContent> UpdateTag(
        int id,
        UpdateTagDto request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(
            new UpdateTagCommand
            {
                Id = id,
                Name = request.Name,
                Color = request.Color,
            },
            cancellationToken);

        return TypedResults.NoContent();
    }

    [EndpointSummary("Delete a tag")]
    public static async Task<NoContent> DeleteTag(
        int id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteTagCommand { Id = id }, cancellationToken);

        return TypedResults.NoContent();
    }
}
