using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Attachments.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.Attachments.Queries.GetAll;

public sealed class GetAllAttachmentsQueryHandler : IRequestHandler<GetAllAttachmentsQuery, List<AttachmentDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllAttachmentsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<AttachmentDto>> Handle(GetAllAttachmentsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Attachments
            .AsNoTracking()
            .Select(attachment => new AttachmentDto
            {
                Id = attachment.Id,
                TaskId = attachment.TaskId,
                UploadedBy = attachment.UploadedBy,
                FileName = attachment.FileName,
                FileUrl = attachment.FileUrl,
                MimeType = attachment.MimeType,
                SizeBytes = attachment.SizeBytes,
                CreatedAt = attachment.CreatedAt,
            })
            .ToListAsync(cancellationToken);
    }
}
