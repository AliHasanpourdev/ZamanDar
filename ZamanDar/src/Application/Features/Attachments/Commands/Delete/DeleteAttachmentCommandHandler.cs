using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.Attachments.Commands.Delete;

public sealed class DeleteAttachmentCommandHandler : IRequestHandler<DeleteAttachmentCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteAttachmentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteAttachmentCommand request, CancellationToken cancellationToken)
    {
        var attachment = await _context.Attachments.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, attachment);

        _context.Attachments.Remove(attachment);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
