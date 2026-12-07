using ZamanDar.Application.Features.Notifications.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.Notifications.Queries.GetAll;

public sealed record GetAllNotificationsQuery : IRequest<List<NotificationDto>>;
