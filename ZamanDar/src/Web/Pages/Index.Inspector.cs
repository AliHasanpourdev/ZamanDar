using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZamanDar.Application.Features.Tasks.Queries.GetAll.Dtos;
using Tag = ZamanDar.Domain.Entities.Tag;
using TaskGraph = ZamanDar.Domain.Entities.TaskGraph;
using WorkStatus = ZamanDar.Domain.Enums.TaskStatus;

namespace ZamanDar.Web.Pages;

public sealed partial class IndexModel
{
    public IReadOnlyList<InspectorItem> Prerequisites { get; private set; } = [];
    public IReadOnlyList<InspectorItem> AvailablePrerequisites { get; private set; } = [];
    public IReadOnlyList<Tag> TaskTags { get; private set; } = [];
    public IReadOnlyList<Tag> AvailableTags { get; private set; } = [];
    public bool HasOpenSubtasks { get; private set; }

    public sealed record InspectorItem(int Id, string Title, WorkStatus Status);

    private static string PrerequisitesMessage =>
        Ui.Text("ابتدا کارهای پیش‌نیاز را تکمیل کن.", "Complete the prerequisite tasks first.");

    private async Task LoadInspectorAsync(int ownerId,
        IReadOnlyList<TaskDto> tasks, CancellationToken cancellationToken)
    {
        var selected = SelectedTask!;
        var prerequisites = (await db.TaskDependencies.AsNoTracking().Where(link => link.TaskId == selected.Id)
            .Select(link => link.PrerequisiteId).ToListAsync(cancellationToken)).ToHashSet();
        var projectTasks = tasks.Where(task => task.ProjectId == selected.ProjectId && task.Id != selected.Id)
            .OrderBy(task => task.Title).Select(task => new InspectorItem(task.Id, task.Title, task.Status)).ToList();
        Prerequisites = projectTasks.Where(task => prerequisites.Contains(task.Id)).ToList();
        AvailablePrerequisites = projectTasks.Where(task => !prerequisites.Contains(task.Id)).ToList();
        var tags = await db.Tags.AsNoTracking().Where(tag => tag.UserId == ownerId)
            .OrderBy(tag => tag.Name).ToListAsync(cancellationToken);
        var assigned = (await db.TaskTags.AsNoTracking().Where(link => link.TaskId == selected.Id)
            .Select(link => link.TagId).ToListAsync(cancellationToken)).ToHashSet();
        TaskTags = tags.Where(tag => assigned.Contains(tag.Id)).ToList();
        AvailableTags = tags.Where(tag => !assigned.Contains(tag.Id)).ToList();
        var descendants = TaskGraph.ReachableFrom(selected.Id, tasks.Where(task => task.ParentTaskId.HasValue)
            .ToLookup(task => task.ParentTaskId!.Value, task => task.Id));
        HasOpenSubtasks = projectTasks.Any(task => descendants.Contains(task.Id) && IsOpen(task.Status));
    }

    public async Task<IActionResult> OnPostCompleteSubtasksAsync(int id, int taskId, CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var ownerId)) return Forbid();
        if (!await OwnsTaskAsync(id, taskId, ownerId, cancellationToken)) return NotFound();
        var tasks = await db.Tasks.Where(task => task.ProjectId == id).ToListAsync(cancellationToken);
        var descendants = TaskGraph.ReachableFrom(taskId, tasks.Where(task => task.ParentTaskId.HasValue)
            .ToLookup(task => task.ParentTaskId!.Value, task => task.Id));
        var open = tasks.Where(task => task.Id != taskId && descendants.Contains(task.Id) && IsOpen(task.Status)).ToList();
        var completing = open.Select(task => task.Id).ToList();
        if (await db.TaskDependencies.AnyAsync(link => completing.Contains(link.TaskId) &&
            !completing.Contains(link.PrerequisiteId) && link.Prerequisite.Status != WorkStatus.Done, cancellationToken))
            return await InspectorErrorAsync(id, taskId, PrerequisitesMessage, cancellationToken);

        var now = clock.GetUtcNow();
        foreach (var task in open)
        {
            task.Status = WorkStatus.Done;
            task.CompletedAt ??= now;
            task.UpdatedAt = now;
        }
        await db.SaveChangesAsync(cancellationToken);
        return InspectorRedirect(id, taskId);
    }

    public async Task<IActionResult> OnPostSetDependencyAsync(int id, int taskId, int prerequisiteId, bool remove,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var ownerId)) return Forbid();
        if (!await OwnsTaskAsync(id, taskId, ownerId, cancellationToken)) return NotFound();
        var tasks = await db.Tasks.AsNoTracking().Where(task => task.ProjectId == id)
            .Select(task => new { task.Id, task.Status }).ToDictionaryAsync(task => task.Id, cancellationToken);
        if (!tasks.TryGetValue(taskId, out var source) || !tasks.TryGetValue(prerequisiteId, out var prerequisite))
            return NotFound();

        var existing = await db.TaskDependencies.FindAsync([taskId, prerequisiteId], cancellationToken);
        if (remove)
        {
            if (existing is not null) db.TaskDependencies.Remove(existing);
        }
        else if (existing is null)
        {
            var links = await db.TaskDependencies.AsNoTracking().Where(link => link.Task.ProjectId == id)
                .ToListAsync(cancellationToken);
            if (taskId == prerequisiteId || TaskGraph.ReachableFrom(prerequisiteId,
                links.ToLookup(link => link.TaskId, link => link.PrerequisiteId)).Contains(taskId))
                return await InspectorErrorAsync(id, taskId,
                    Ui.Text("این پیش‌نیاز وابستگی دوری ایجاد می‌کند.", "This prerequisite would create a dependency cycle."), cancellationToken);
            if (source.Status == WorkStatus.Done && prerequisite.Status != WorkStatus.Done)
                return await InspectorErrorAsync(id, taskId, PrerequisitesMessage, cancellationToken);
            db.TaskDependencies.Add(new() { TaskId = taskId, PrerequisiteId = prerequisiteId });
        }
        await db.SaveChangesAsync(cancellationToken);
        return InspectorRedirect(id, taskId);
    }

    public async Task<IActionResult> OnPostSetTaskTagAsync(int id, int taskId, int tagId, bool remove,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var ownerId)) return Forbid();
        if (!await OwnsTaskAsync(id, taskId, ownerId, cancellationToken) ||
            !await db.Tags.AnyAsync(tag => tag.Id == tagId && tag.UserId == ownerId, cancellationToken))
            return NotFound();
        var existing = await db.TaskTags.FindAsync([taskId, tagId], cancellationToken);
        if (remove && existing is not null) db.TaskTags.Remove(existing);
        if (!remove && existing is null) db.TaskTags.Add(new() { TaskId = taskId, TagId = tagId });
        await db.SaveChangesAsync(cancellationToken);
        return InspectorRedirect(id, taskId);
    }

    public async Task<IActionResult> OnPostCreateTaskTagAsync(int id, int taskId, string? name, CancellationToken cancellationToken)
    {
        if (!int.TryParse(user.Id, out var ownerId)) return Forbid();
        if (!await OwnsTaskAsync(id, taskId, ownerId, cancellationToken)) return NotFound();
        name = name?.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > 50)
            return await InspectorErrorAsync(id, taskId,
                Ui.Text("نام برچسب باید بین ۱ و ۵۰ نویسه باشد.", "Enter a tag name between 1 and 50 characters."), cancellationToken);
        var tag = await db.Tags.SingleOrDefaultAsync(tag => tag.UserId == ownerId && tag.Name == name, cancellationToken);
        if (tag is null)
            db.TaskTags.Add(new() { TaskId = taskId, Tag = new() { UserId = ownerId, Name = name } });
        else if (!await db.TaskTags.AnyAsync(link => link.TaskId == taskId && link.TagId == tag.Id, cancellationToken))
            db.TaskTags.Add(new() { TaskId = taskId, TagId = tag.Id });
        await db.SaveChangesAsync(cancellationToken);
        return InspectorRedirect(id, taskId);
    }

    private Task<bool> OwnsTaskAsync(int id, int taskId, int ownerId, CancellationToken cancellationToken) =>
        db.Tasks.AnyAsync(task => task.Id == taskId && task.ProjectId == id && task.Project.OwnerId == ownerId, cancellationToken);

    private Task<bool> IsBlockedAsync(int taskId, CancellationToken cancellationToken) =>
        db.TaskDependencies.AnyAsync(link => link.TaskId == taskId && link.Prerequisite.Status != WorkStatus.Done, cancellationToken);

    private static bool IsOpen(WorkStatus status) => status is WorkStatus.Todo or WorkStatus.InProgress;

    private IActionResult InspectorRedirect(int id, int taskId) =>
        RedirectToPage("/Index", null, new { id, openTask = taskId }, "task-inspector");

    private async Task<IActionResult> InspectorErrorAsync(int id, int taskId, string message, CancellationToken cancellationToken)
    {
        ModelState.AddModelError("", message);
        return await OnGetAsync(id, null, false, null, null, cancellationToken, openTask: taskId);
    }
}
