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
public sealed partial class IndexModel(ISender sender, IUser user, IApplicationDbContext db, TimeProvider clock) : PageModel
{
    public IReadOnlyList<ProjectDto> Groups { get; private set; } = [];
    public ProjectDto? Group { get; private set; }
    public IReadOnlyList<TaskDto> Tasks { get; private set; } = [];
    public TaskDto? EditingTask { get; private set; }
    public bool EditingGroup { get; private set; }
    public int? ParentTaskId { get; private set; }
    public ILookup<int?, TaskDto> Children { get; private set; } = Array.Empty<TaskDto>().ToLookup(task => task.ParentTaskId);
    public IReadOnlySet<int> ExpandedTasks { get; private set; } = new HashSet<int>();
    public TaskDto? SelectedTask { get; private set; }
    public int TaskCount { get; private set; }
    public int CompletedCount { get; private set; }
    public string WorkspaceView { get; private set; } = "today";
    public string? Search { get; private set; }
    public DateTimeOffset Today { get; private set; }
    public IReadOnlyDictionary<int, int> GroupCounts { get; private set; } = new Dictionary<int, int>();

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
            Url = Url.Page("/Index", null, new { id = task.ProjectId, openTask = task.Id }, "task-inspector")
        }));
    }

    public async Task<IActionResult> OnGetAsync(int? id, int? editTask, bool editGroup, WorkStatus? status,
        short? priority, CancellationToken cancellationToken, int? parentTaskId = null, int? openTask = null,
        string? view = null, string? q = null)
    {
        if (!int.TryParse(user.Id, out var ownerId)) return Forbid();

        Groups = (await sender.Send(new GetAllProjectsQuery(), cancellationToken))
            .Where(project => project.OwnerId == ownerId).ToList();
        Group = Groups.FirstOrDefault(project => project.Id == id);
        if (id.HasValue && Group is null) return NotFound();
        Today = clock.GetUtcNow();
        Search = string.IsNullOrWhiteSpace(q) ? null : q.Trim();
        WorkspaceView = id.HasValue ? "group" : view is "inbox" or "upcoming" or "projects" or "completed" or "settings" ? view : "today";
        var ownedProjects = Groups.Select(project => project.Id).ToHashSet();
        var ownedTasks = (await sender.Send(new GetAllTasksQuery(), cancellationToken))
            .Where(task => ownedProjects.Contains(task.ProjectId)).ToList();
        GroupCounts = ownedTasks.GroupBy(task => task.ProjectId).ToDictionary(tasks => tasks.Key, tasks => tasks.Count());
        var groupTasks = id.HasValue ? ownedTasks.Where(task => task.ProjectId == id).ToList() : ownedTasks;
        EditingTask = groupTasks.FirstOrDefault(task => task.Id == editTask);
        if (editTask.HasValue && EditingTask is null) return NotFound();
        if (parentTaskId.HasValue && !groupTasks.Any(task => task.Id == parentTaskId)) return NotFound();
        ParentTaskId = EditingTask?.ParentTaskId ?? parentTaskId;
        var taskIds = groupTasks.Select(task => task.Id).ToHashSet();
        Children = groupTasks.ToLookup(task => taskIds.Contains(task.ParentTaskId ?? 0) ? task.ParentTaskId : null);

        EditingGroup = editGroup;
        var matchingIds = groupTasks.Where(task =>
            (Search is not null || WorkspaceView switch
            {
                "today" => (task.DueAt ?? task.RemindAt)?.UtcDateTime.Date == Today.UtcDateTime.Date,
                "upcoming" => (task.DueAt ?? task.RemindAt)?.UtcDateTime.Date > Today.UtcDateTime.Date && task.Status != WorkStatus.Done,
                "inbox" => task.DueAt is null && task.RemindAt is null && task.Status != WorkStatus.Done,
                "completed" => task.Status == WorkStatus.Done,
                _ => true
            }) &&
            (Search is null || task.Title.Contains(Search, StringComparison.CurrentCultureIgnoreCase) ||
                task.Description?.Contains(Search, StringComparison.CurrentCultureIgnoreCase) == true) &&
            (status is null || (status == WorkStatus.Done ? task.Status >= WorkStatus.Done : task.Status == status)) &&
            (priority is null || (priority == 1 ? task.Priority <= 1 :
                priority == 4 ? task.Priority >= 4 : task.Priority is > 1 and < 4))).Select(task => task.Id).ToHashSet();
        var byId = groupTasks.ToDictionary(task => task.Id);
        TaskCount = matchingIds.Count;
        CompletedCount = groupTasks.Count(task => matchingIds.Contains(task.Id) && task.Status == WorkStatus.Done);
        if ((openTask ?? editTask ?? parentTaskId) is int selectedId)
            SelectedTask = byId.GetValueOrDefault(selectedId);
        if (SelectedTask is not null)
            await LoadInspectorAsync(ownerId, groupTasks, cancellationToken);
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
        Tasks = Children[null].Where(task => matchingIds.Contains(task.Id))
            .OrderBy(task => task.DueAt ?? task.RemindAt ?? DateTimeOffset.MaxValue).ThenBy(task => task.Id).ToList();
        return Page();
    }

    public async Task<IActionResult> OnPostQuickAddAsync(int? id, string? title, string? view, CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var ownerId)) return Forbid();
        if (id is null || await FindGroupAsync(id.Value, ownerId, cancellationToken) is null) return NotFound();
        if (!string.IsNullOrWhiteSpace(title) && title.Trim().Length <= 200)
        {
            await sender.Send(new CreateTaskCommand
            {
                ProjectId = id.Value, CreatorId = ownerId, Title = title.Trim(),
                DueAt = view == "today" ? new DateTimeOffset(clock.GetUtcNow().UtcDateTime.Date, TimeSpan.Zero) : null
            }, cancellationToken);
        }
        return view == "today" ? RedirectToPage("/Index") : RedirectToPage("/Index", new { id });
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
            return await OnGetAsync(id, null, true, null, null, cancellationToken, view: "projects");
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
        if (input.MinutesBeforeDue is int minutes && (input.RemindAt is not null ||
            Domain.Entities.Reminder.RelativeTime(input.DueUtc, minutes) is null))
            ModelState.AddModelError("", Ui.Text("برای یادآوری نسبی، مهلت را مشخص و زمان ثابت یادآوری را خالی کن.",
                "For a relative reminder, set a deadline and leave the fixed reminder time blank."));
        if (input.DueDate is null && input.DueTime is not null)
            ModelState.AddModelError("", Ui.Text("تاریخ مهلت را هم وارد کن.", "Enter a due date as well."));
        if (task is not null && input.Status == WorkStatus.Done && task.Status != WorkStatus.Done &&
            await IsBlockedAsync(task.Id, cancellationToken))
            ModelState.AddModelError("", PrerequisitesMessage);
        SubmittedTask = input;
        if (!ModelState.IsValid)
        {
            return await OnGetAsync(id, taskId, false, null, null, cancellationToken, parentTaskId);
        }

        if (task is null)
            await sender.Send(new CreateTaskCommand
            {
                ProjectId = id, CreatorId = ownerId, Title = input.Title, Description = input.Description,
                Status = input.Status, Priority = input.Priority, DueAt = input.DueUtc, ParentTaskId = parentTaskId,
                Color = input.Color, RemindAt = input.ReminderUtc, MinutesBeforeDue = input.MinutesBeforeDue
            }, cancellationToken);
        else
            await sender.Send(new UpdateTaskCommand
            {
                Id = task.Id, Title = input.Title, Description = input.Description, Status = input.Status,
                Priority = input.Priority, DueAt = input.DueUtc, AssigneeId = task.AssigneeId, ParentTaskId = task.ParentTaskId,
                StartAt = task.StartAt, RecurrenceRule = task.RecurrenceRule, Color = input.Color,
                RemindAt = input.ReminderUtc, MinutesBeforeDue = input.MinutesBeforeDue, UpdateAppearanceAndReminder = true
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
        if (completed && task.Status != WorkStatus.Done && await IsBlockedAsync(task.Id, cancellationToken))
            return await InspectorErrorAsync(id, task.Id, PrerequisitesMessage, cancellationToken);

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

    public TaskInput? SubmittedTask { get; private set; }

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

        public TimeOnly? DueTime { get; set; }

        [Range(1, int.MaxValue)]
        public int? MinutesBeforeDue { get; set; }

        public DateTimeOffset? DueUtc => DueDate is { } date
            ? new DateTimeOffset(date.ToDateTime(DueTime ?? TimeOnly.MinValue), TimeSpan.Zero) : null;
    }
}
