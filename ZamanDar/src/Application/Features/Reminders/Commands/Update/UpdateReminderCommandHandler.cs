using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.Reminders.Commands.Update;

public sealed class UpdateReminderCommandHandler : IRequestHandler<UpdateReminderCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateReminderCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateReminderCommand request, CancellationToken cancellationToken)
    {
        var reminder = await _context.Reminders.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, reminder);

        reminder.RemindAt = request.RemindAt;
        reminder.MinutesBeforeDue = null;
        reminder.Channel = request.Channel;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
