using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.Notifications.Commands.Update;

public sealed class UpdateNotificationCommandHandler : IRequestHandler<UpdateNotificationCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateNotificationCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = await _context.Notifications.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, notification);

        notification.Type = request.Type.Trim();
        notification.Payload = request.Payload;
        notification.IsRead = request.IsRead;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
