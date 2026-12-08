using ZamanDar.Application.Common.Interfaces;
using TaskEntity = ZamanDar.Domain.Entities.Task;

namespace ZamanDar.Application.Features.Tasks.Commands.Create;

public sealed class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateTaskCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var task = new TaskEntity
        {
            ProjectId = request.ProjectId,
            CreatorId = request.CreatorId,
            Title = request.Title.Trim(),
            Description = request.Description,
            Color = request.Color,
            AssigneeId = request.AssigneeId,
            ParentTaskId = request.ParentTaskId,
            Status = request.Status,
            Priority = request.Priority,
            DueAt = request.DueAt,
            StartAt = request.StartAt,
            RecurrenceRule = request.RecurrenceRule,
            CreatedAt = now,
            UpdatedAt = now,
        };

        var reminderTime = request.MinutesBeforeDue is int minutes
            ? Domain.Entities.Reminder.RelativeTime(request.DueAt, minutes) : request.RemindAt;
        if (reminderTime is { } remindAt)
            task.Reminders.Add(new() { RemindAt = remindAt, MinutesBeforeDue = request.MinutesBeforeDue });

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync(cancellationToken);

        return task.Id;
    }
}
