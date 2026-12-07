using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Reminders.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.Reminders.Queries.GetAll;

public sealed class GetAllRemindersQueryHandler : IRequestHandler<GetAllRemindersQuery, List<ReminderDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllRemindersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ReminderDto>> Handle(GetAllRemindersQuery request, CancellationToken cancellationToken)
    {
        return await _context.Reminders
            .AsNoTracking()
            .Select(reminder => new ReminderDto
            {
                Id = reminder.Id,
                TaskId = reminder.TaskId,
                RemindAt = reminder.RemindAt,
                Channel = reminder.Channel,
                IsSent = reminder.IsSent,
                SentAt = reminder.SentAt,
            })
            .ToListAsync(cancellationToken);
    }
}
