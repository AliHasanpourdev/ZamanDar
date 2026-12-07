using ZamanDar.Application.Features.Reminders.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.Reminders.Queries.GetAll;

public sealed record GetAllRemindersQuery : IRequest<List<ReminderDto>>;
