using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.Attachments.Commands.Create;

public sealed class CreateAttachmentCommandHandler : IRequestHandler<CreateAttachmentCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateAttachmentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateAttachmentCommand request, CancellationToken cancellationToken)
    {
        var attachment = new Attachment
        {
            TaskId = request.TaskId,
            UploadedBy = request.UploadedBy,
            FileName = request.FileName.Trim(),
            FileUrl = request.FileUrl,
            MimeType = request.MimeType,
            SizeBytes = request.SizeBytes,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        _context.Attachments.Add(attachment);
        await _context.SaveChangesAsync(cancellationToken);

        return attachment.Id;
    }
}
