using Microsoft.AspNetCore.Http.HttpResults;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Attachments.Commands.Create;
using ZamanDar.Application.Features.Attachments.Commands.Create.Dtos;
using ZamanDar.Application.Features.Attachments.Commands.Delete;
using ZamanDar.Application.Features.Attachments.Commands.Update;
using ZamanDar.Application.Features.Attachments.Commands.Update.Dtos;
using ZamanDar.Application.Features.Attachments.Queries.GetAll;
using ZamanDar.Application.Features.Attachments.Queries.GetAll.Dtos;

namespace ZamanDar.Web.Endpoints;

public class Attachments : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateAttachment).RequireAuthorization();
        groupBuilder.MapGet(GetAllAttachments).RequireAuthorization();
        groupBuilder.MapPut(UpdateAttachment, "{id:int}").RequireAuthorization();
        groupBuilder.MapDelete(DeleteAttachment, "{id:int}").RequireAuthorization();
    }

    [EndpointSummary("Create an attachment")]
    public static async Task<Results<Created<int>, UnauthorizedHttpResult>> CreateAttachment(
        CreateAttachmentDto request,
        IUser user,
        ISender sender,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var uploadedBy))
        {
            return TypedResults.Unauthorized();
        }

        var id = await sender.Send(
            new CreateAttachmentCommand
            {
                TaskId = request.TaskId,
                UploadedBy = uploadedBy,
                FileName = request.FileName,
                FileUrl = request.FileUrl,
                MimeType = request.MimeType,
                SizeBytes = request.SizeBytes,
            },
            cancellationToken);

        return TypedResults.Created($"/api/Attachments/{id}", id);
    }

    [EndpointSummary("Get all attachments")]
    public static async Task<Ok<List<AttachmentDto>>> GetAllAttachments(
        ISender sender,
        CancellationToken cancellationToken)
    {
        var attachments = await sender.Send(new GetAllAttachmentsQuery(), cancellationToken);

        return TypedResults.Ok(attachments);
    }

    [EndpointSummary("Update an attachment")]
    public static async Task<NoContent> UpdateAttachment(
        int id,
        UpdateAttachmentDto request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(
            new UpdateAttachmentCommand
            {
                Id = id,
                FileName = request.FileName,
                FileUrl = request.FileUrl,
                MimeType = request.MimeType,
                SizeBytes = request.SizeBytes,
            },
            cancellationToken);

        return TypedResults.NoContent();
    }

    [EndpointSummary("Delete an attachment")]
    public static async Task<NoContent> DeleteAttachment(
        int id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteAttachmentCommand { Id = id }, cancellationToken);

        return TypedResults.NoContent();
    }
}
