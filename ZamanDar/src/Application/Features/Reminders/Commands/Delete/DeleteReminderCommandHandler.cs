using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Entities;

namespace ZamanDar.Application.Features.Reminders.Commands.Delete;

public sealed class DeleteReminderCommandHandler : IRequestHandler<DeleteReminderCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteReminderCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteReminderCommand request, CancellationToken cancellationToken)
    {
        var reminder = await _context.Reminders.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, reminder);

        _context.Reminders.Remove(reminder);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
