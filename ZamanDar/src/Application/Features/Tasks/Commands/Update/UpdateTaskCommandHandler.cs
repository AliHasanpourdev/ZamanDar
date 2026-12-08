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
        if (request.Status == Domain.Enums.TaskStatus.Done && task.Status != request.Status &&
            await _context.Tasks.AnyAsync(candidate => candidate.Id == task.Id && candidate.Dependencies.Any(
                link => link.Prerequisite.Status != Domain.Enums.TaskStatus.Done), cancellationToken))
        {
            throw new Common.Exceptions.ValidationException(
                [new(nameof(request.Status), "Complete the prerequisite tasks first.")]);
        }
        var dueChanged = task.DueAt != request.DueAt;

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
            var reminderTime = request.MinutesBeforeDue is int minutes
                ? Domain.Entities.Reminder.RelativeTime(request.DueAt, minutes) : request.RemindAt;
            if (reminders.Count != 1 || reminders[0].RemindAt != reminderTime ||
                reminders[0].MinutesBeforeDue != request.MinutesBeforeDue)
            {
                _context.Reminders.RemoveRange(reminders);
                if (reminderTime is { } remindAt)
                    _context.Reminders.Add(new()
                    {
                        TaskId = task.Id, RemindAt = remindAt, MinutesBeforeDue = request.MinutesBeforeDue
                    });
            }
        }
        else if (dueChanged)
        {
            var relativeReminders = await _context.Reminders
                .Where(reminder => reminder.TaskId == task.Id && reminder.MinutesBeforeDue != null)
                .ToListAsync(cancellationToken);
            foreach (var reminder in relativeReminders)
            {
                if (Domain.Entities.Reminder.RelativeTime(task.DueAt, reminder.MinutesBeforeDue!.Value) is not { } next)
                    _context.Reminders.Remove(reminder);
                else
                {
                    reminder.RemindAt = next;
                    reminder.IsSent = false;
                    reminder.SentAt = null;
                }
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
