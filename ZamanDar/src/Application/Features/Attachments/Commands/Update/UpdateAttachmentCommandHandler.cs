using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.Attachments.Commands.Update;

public sealed class UpdateAttachmentCommandHandler : IRequestHandler<UpdateAttachmentCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateAttachmentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateAttachmentCommand request, CancellationToken cancellationToken)
    {
        var attachment = await _context.Attachments.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, attachment);

        attachment.FileName = request.FileName.Trim();
        attachment.FileUrl = request.FileUrl;
        attachment.MimeType = request.MimeType;
        attachment.SizeBytes = request.SizeBytes;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
