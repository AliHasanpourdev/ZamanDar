using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.Notifications.Commands.Delete;

public sealed class DeleteNotificationCommandHandler : IRequestHandler<DeleteNotificationCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteNotificationCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = await _context.Notifications.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, notification);

        _context.Notifications.Remove(notification);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
