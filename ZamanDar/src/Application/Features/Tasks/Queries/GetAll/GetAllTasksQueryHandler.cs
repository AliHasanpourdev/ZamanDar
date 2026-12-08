using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Tasks.Queries.GetAll.Dtos;

namespace ZamanDar.Application.Features.Tasks.Queries.GetAll;

public sealed class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, List<TaskDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllTasksQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        return await _context.Tasks
            .AsNoTracking()
            .Select(task => new TaskDto
            {
                Id = task.Id,
                ProjectId = task.ProjectId,
                CreatorId = task.CreatorId,
                AssigneeId = task.AssigneeId,
                ParentTaskId = task.ParentTaskId,
                Title = task.Title,
                Description = task.Description,
                Color = task.Color,
                RemindAt = task.Reminders.Where(reminder => reminder.Channel == Domain.Enums.ReminderChannel.Push)
                    .Select(reminder => (DateTimeOffset?)reminder.RemindAt).Min(),
                MinutesBeforeDue = task.Reminders.Where(reminder => reminder.Channel == Domain.Enums.ReminderChannel.Push)
                    .OrderBy(reminder => reminder.RemindAt).ThenBy(reminder => reminder.Id)
                    .Select(reminder => reminder.MinutesBeforeDue).FirstOrDefault(),
                Status = task.Status,
                Priority = task.Priority,
                DueAt = task.DueAt,
                StartAt = task.StartAt,
                CompletedAt = task.CompletedAt,
                SortOrder = task.SortOrder,
                RecurrenceRule = task.RecurrenceRule,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
            })
            .ToListAsync(cancellationToken);
    }
}
