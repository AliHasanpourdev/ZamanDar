using ZamanDar.Application.Common.Interfaces;
using TaskEntity = ZamanDar.Domain.Entities.Task;

namespace ZamanDar.Application.Features.Tasks.Commands.Update;

public sealed class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateTaskCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _context.Tasks.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, task);

        task.Title = request.Title.Trim();
        task.Description = request.Description;
        task.AssigneeId = request.AssigneeId;
        task.ParentTaskId = request.ParentTaskId;
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.DueAt = request.DueAt;
        task.StartAt = request.StartAt;
        task.RecurrenceRule = request.RecurrenceRule;
        task.UpdatedAt = DateTimeOffset.UtcNow;

        if (request.UpdateAppearanceAndReminder)
        {
            task.Color = request.Color;
            var reminders = await _context.Reminders.Where(reminder => reminder.TaskId == task.Id &&
                    reminder.Channel == Domain.Enums.ReminderChannel.Push)
                .ToListAsync(cancellationToken);
            if (reminders.Count != 1 || reminders[0].RemindAt != request.RemindAt)
            {
                _context.Reminders.RemoveRange(reminders);
                if (request.RemindAt is { } remindAt)
                    _context.Reminders.Add(new() { TaskId = task.Id, RemindAt = remindAt });
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
