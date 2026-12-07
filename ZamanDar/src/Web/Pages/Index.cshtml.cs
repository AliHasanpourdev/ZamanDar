using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Projects.Commands.Create;
using ZamanDar.Application.Features.Projects.Commands.Delete;
using ZamanDar.Application.Features.Projects.Commands.Update;
using ZamanDar.Application.Features.Projects.Queries.GetAll;
using ZamanDar.Application.Features.Projects.Queries.GetAll.Dtos;
using ZamanDar.Application.Features.Tasks.Commands.Create;
using ZamanDar.Application.Features.Tasks.Commands.Delete;
using ZamanDar.Application.Features.Tasks.Commands.Update;
using ZamanDar.Application.Features.Tasks.Queries.GetAll;
using ZamanDar.Application.Features.Tasks.Queries.GetAll.Dtos;
using WorkStatus = ZamanDar.Domain.Enums.TaskStatus;

namespace ZamanDar.Web.Pages;

[Authorize]
public sealed class IndexModel(ISender sender, IUser user, IApplicationDbContext db, TimeProvider clock) : PageModel
{
    public IReadOnlyList<ProjectDto> Groups { get; private set; } = [];
    public ProjectDto? Group { get; private set; }
    public IReadOnlyList<TaskDto> Tasks { get; private set; } = [];
    public TaskDto? EditingTask { get; private set; }
    public bool EditingGroup { get; private set; }
    public int? ParentTaskId { get; private set; }
    public ILookup<int?, TaskDto> Children { get; private set; } = Array.Empty<TaskDto>().ToLookup(task => task.ParentTaskId);
    public IReadOnlySet<int> ExpandedTasks { get; private set; } = new HashSet<int>();

    public async Task<IActionResult> OnGetRemindersAsync(CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var ownerId)) return Forbid();
        var now = clock.GetUtcNow();
        var due = await db.Tasks.AsNoTracking()
            .Where(task => task.Project.OwnerId == ownerId &&
                (task.Status == WorkStatus.Todo || task.Status == WorkStatus.InProgress) &&
                task.Reminders.Any(reminder => reminder.Channel == Domain.Enums.ReminderChannel.Push &&
                    !reminder.IsSent && reminder.RemindAt <= now))
            .OrderBy(task => task.Id)
            .Select(task => new { task.Id, task.ProjectId, task.Title })
            .ToListAsync(cancellationToken);
        Response.Headers.CacheControl = "no-store";
        return new JsonResult(due.Select(task => new
        {
            task.Title,
            Url = Url.Page("/Index", null, new { id = task.ProjectId, openTask = task.Id }, $"task-{task.Id}")
        }));
    }

    public async Task<IActionResult> OnGetAsync(int? id, int? editTask, bool editGroup, WorkStatus? status,
        short? priority, CancellationToken cancellationToken, int? parentTaskId = null, int? openTask = null)
    {
        if (!int.TryParse(user.Id, out var ownerId)) return Forbid();

        Groups = (await sender.Send(new GetAllProjectsQuery(), cancellationToken))
            .Where(project => project.OwnerId == ownerId).ToList();
        if (id is null)
        {
            EditingGroup = editGroup;
            return Page();
        }

        Group = Groups.FirstOrDefault(project => project.Id == id);
        if (Group is null) return NotFound();

        var groupTasks = (await sender.Send(new GetAllTasksQuery(), cancellationToken))
            .Where(task => task.ProjectId == id).ToList();
        EditingTask = groupTasks.FirstOrDefault(task => task.Id == editTask);
        if (editTask.HasValue && EditingTask is null) return NotFound();
        if (parentTaskId.HasValue && !groupTasks.Any(task => task.Id == parentTaskId)) return NotFound();
        ParentTaskId = EditingTask?.ParentTaskId ?? parentTaskId;
        var taskIds = groupTasks.Select(task => task.Id).ToHashSet();
        Children = groupTasks.ToLookup(task => taskIds.Contains(task.ParentTaskId ?? 0) ? task.ParentTaskId : null);

        EditingGroup = editGroup;
        var matchingIds = groupTasks.Where(task =>
            (status is null || (status == WorkStatus.Done ? task.Status >= WorkStatus.Done : task.Status == status)) &&
            (priority is null || (priority == 1 ? task.Priority <= 1 :
                priority == 4 ? task.Priority >= 4 : task.Priority is > 1 and < 4))).Select(task => task.Id).ToHashSet();
        var byId = groupTasks.ToDictionary(task => task.Id);
        var expanded = new HashSet<int>();
        var currentId = openTask ?? editTask ?? parentTaskId;
        while (currentId is int taskId && byId.TryGetValue(taskId, out var selected) && expanded.Add(taskId))
            currentId = selected.ParentTaskId;
        ExpandedTasks = expanded;
        foreach (var match in matchingIds.ToArray())
        {
            var current = byId[match];
            while (current.ParentTaskId is int parent && byId.TryGetValue(parent, out var ancestor) && matchingIds.Add(parent))
                current = ancestor;
        }
        Children = Children.SelectMany(branch => branch).Where(task => matchingIds.Contains(task.Id))
            .ToLookup(task => taskIds.Contains(task.ParentTaskId ?? 0) ? task.ParentTaskId : null);
        Tasks = Children[null].ToList();
        return Page();
    }

    public async Task<IActionResult> OnPostSaveGroupAsync(int? id, [Required, StringLength(100)] string name,
        [RegularExpression("^#[0-9A-Fa-f]{6}$")] string? color,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var ownerId)) return Forbid();
        var group = id.HasValue ? await FindGroupAsync(id.Value, ownerId, cancellationToken) : null;
        if (id.HasValue && group is null) return NotFound();
        if (!ModelState.IsValid)
        {
            return await OnGetAsync(id, null, true, null, null, cancellationToken);
        }

        if (group is null)
            id = await sender.Send(new CreateProjectCommand { OwnerId = ownerId, Name = name, Color = color }, cancellationToken);
        else
            await sender.Send(new UpdateProjectCommand
            {
                Id = group.Id, Name = name, Description = group.Description, Color = color
            }, cancellationToken);

        return RedirectToPage("/Index", new { id });
    }

    public async Task<IActionResult> OnPostDeleteGroupAsync(int id, CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var ownerId)) return Forbid();
        if (await FindGroupAsync(id, ownerId, cancellationToken) is null) return NotFound();

        await sender.Send(new DeleteProjectCommand { Id = id }, cancellationToken);
        return RedirectToPage("/Index", new { id = (int?)null });
    }

    public async Task<IActionResult> OnPostSaveTaskAsync(int id, int? taskId, int? parentTaskId, TaskInput input,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var ownerId)) return Forbid();
        if (await FindGroupAsync(id, ownerId, cancellationToken) is null) return NotFound();

        var task = taskId.HasValue ? await FindTaskAsync(id, taskId.Value, cancellationToken) : null;
        if (taskId.HasValue && task is null) return NotFound();
        if (task is null && parentTaskId.HasValue &&
            await FindTaskAsync(id, parentTaskId.Value, cancellationToken) is null) return NotFound();
        if (!ModelState.IsValid)
        {
            return await OnGetAsync(id, taskId, false, null, null, cancellationToken, parentTaskId);
        }

        DateTimeOffset? dueAt = input.DueDate is { } date
            ? new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero) : null;
        if (task is null)
            await sender.Send(new CreateTaskCommand
            {
                ProjectId = id, CreatorId = ownerId, Title = input.Title, Description = input.Description,
                Status = input.Status, Priority = input.Priority, DueAt = dueAt, ParentTaskId = parentTaskId,
                Color = input.Color, RemindAt = input.ReminderUtc
            }, cancellationToken);
        else
            await sender.Send(new UpdateTaskCommand
            {
                Id = task.Id, Title = input.Title, Description = input.Description, Status = input.Status,
                Priority = input.Priority, DueAt = dueAt, AssigneeId = task.AssigneeId, ParentTaskId = task.ParentTaskId,
                StartAt = task.StartAt, RecurrenceRule = task.RecurrenceRule, Color = input.Color,
                RemindAt = input.ReminderUtc, UpdateAppearanceAndReminder = true
            }, cancellationToken);

        return RedirectToPage(new { id, openTask = taskId ?? parentTaskId });
    }

    public async Task<IActionResult> OnPostToggleTaskAsync(int id, int taskId, bool completed,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var ownerId)) return Forbid();
        if (await FindGroupAsync(id, ownerId, cancellationToken) is null) return NotFound();
        var task = await FindTaskAsync(id, taskId, cancellationToken);
        if (task is null) return NotFound();

        await sender.Send(new UpdateTaskCommand
        {
            Id = task.Id, Title = task.Title, Description = task.Description, Status = completed ? WorkStatus.Done : WorkStatus.Todo,
            Priority = task.Priority, DueAt = task.DueAt, AssigneeId = task.AssigneeId, ParentTaskId = task.ParentTaskId,
            StartAt = task.StartAt, RecurrenceRule = task.RecurrenceRule
        }, cancellationToken);
        return RedirectToPage("/Index", new { id, openTask = task.ParentTaskId });
    }

    public async Task<IActionResult> OnPostDeleteTaskAsync(int id, int taskId, CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var ownerId)) return Forbid();
        if (await FindGroupAsync(id, ownerId, cancellationToken) is null ||
            await FindTaskAsync(id, taskId, cancellationToken) is null) return NotFound();

        await sender.Send(new DeleteTaskCommand { Id = taskId }, cancellationToken);
        return RedirectToPage(new { id });
    }

    private async Task<ProjectDto?> FindGroupAsync(int id, int ownerId, CancellationToken cancellationToken) =>
        (await sender.Send(new GetAllProjectsQuery(), cancellationToken))
            .Find(project => project.Id == id && project.OwnerId == ownerId);

    private async Task<TaskDto?> FindTaskAsync(int id, int taskId, CancellationToken cancellationToken) =>
        (await sender.Send(new GetAllTasksQuery(), cancellationToken))
            .Find(task => task.Id == taskId && task.ProjectId == id);

    public sealed class TaskInput
    {
        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [RegularExpression("^#[0-9A-Fa-f]{6}$")]
        public string? Color { get; set; }

        public DateTime? RemindAt { get; set; }

        public DateTimeOffset? ReminderUtc => RemindAt is { } value ? new DateTimeOffset(
            DateTime.SpecifyKind(value, DateTimeKind.Unspecified), TimeSpan.Zero) : null;

        [EnumDataType(typeof(WorkStatus))]
        public WorkStatus Status { get; set; }

        [Range(1, 4)]
        public short Priority { get; set; } = 2;

        public DateOnly? DueDate { get; set; }
    }
}
