using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.Reminders.Commands.Create;

public sealed class CreateReminderCommandHandler : IRequestHandler<CreateReminderCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateReminderCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateReminderCommand request, CancellationToken cancellationToken)
    {
        var reminder = new Reminder
        {
            TaskId = request.TaskId,
            RemindAt = request.RemindAt,
            Channel = request.Channel,
        };

        _context.Reminders.Add(reminder);
        await _context.SaveChangesAsync(cancellationToken);

        return reminder.Id;
    }
}
