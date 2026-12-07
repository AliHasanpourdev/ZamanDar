using ZamanDar.Application.Features.Attachments.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.Attachments.Queries.GetAll;

public sealed record GetAllAttachmentsQuery : IRequest<List<AttachmentDto>>;
