using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Notifications.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.Notifications.Queries.GetAll;

public sealed class GetAllNotificationsQueryHandler
    : IRequestHandler<GetAllNotificationsQuery, List<NotificationDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllNotificationsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<NotificationDto>> Handle(
        GetAllNotificationsQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.Notifications
            .AsNoTracking()
            .Select(notification => new NotificationDto
            {
                Id = notification.Id,
                UserId = notification.UserId,
                Type = notification.Type,
                Payload = notification.Payload,
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt,
            })
            .ToListAsync(cancellationToken);
    }
}
