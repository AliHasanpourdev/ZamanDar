using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Exceptions;
using ZamanDar.Application.Features.Tasks.Commands.Create;
using ZamanDar.Application.Features.Tasks.Commands.Update;
using ZamanDar.Application.UnitTests.Common;
using WorkStatus = ZamanDar.Domain.Enums.TaskStatus;

namespace ZamanDar.Application.UnitTests.Features.Tasks.Commands.Update;

public class TaskSchedulingTests
{
    [Test]
    public async Task Handle_DeadlineChanges_ReschedulesRelativeReminderAndKeepsFixedReminder()
    {
        await using var db = TestApplicationDbContext.Create();
        var due = new DateTimeOffset(2027, 1, 1, 10, 0, 0, TimeSpan.Zero);
        var id = await new CreateTaskCommandHandler(db).Handle(new()
        {
            ProjectId = 1, CreatorId = 1, Title = "Task", DueAt = due, MinutesBeforeDue = 10
        }, CancellationToken.None);
        var relative = await db.Reminders.SingleAsync();
        relative.RemindAt.ShouldBe(due.AddMinutes(-10));
        relative.MinutesBeforeDue.ShouldBe(10);
        relative.IsSent = true;
        relative.SentAt = due;
        var fixedReminder = new Domain.Entities.Reminder { TaskId = id, RemindAt = due };
        db.Reminders.Add(fixedReminder);
        await db.SaveChangesAsync();

        var handler = new UpdateTaskCommandHandler(db);
        await handler.Handle(new() { Id = id, Title = "Task", DueAt = due.AddDays(1) }, CancellationToken.None);

        relative.RemindAt.ShouldBe(due.AddDays(1).AddMinutes(-10));
        relative.IsSent.ShouldBeFalse();
        relative.SentAt.ShouldBeNull();
        fixedReminder.RemindAt.ShouldBe(due);

        await handler.Handle(new() { Id = id, Title = "Task" }, CancellationToken.None);
        (await db.Reminders.SingleAsync()).Id.ShouldBe(fixedReminder.Id);
    }

    [Test]
    public async Task Handle_IncompletePrerequisite_BlocksCompletionUntilPrerequisiteIsDone()
    {
        await using var db = TestApplicationDbContext.Create();
        var create = new CreateTaskCommandHandler(db);
        var prerequisite = await create.Handle(new() { ProjectId = 1, CreatorId = 1, Title = "First" }, CancellationToken.None);
        var id = await create.Handle(new() { ProjectId = 1, CreatorId = 1, Title = "Second" }, CancellationToken.None);
        db.TaskDependencies.Add(new() { TaskId = id, PrerequisiteId = prerequisite });
        await db.SaveChangesAsync();
        var update = new UpdateTaskCommandHandler(db);
        var complete = new UpdateTaskCommand { Id = id, Title = "Second", Status = WorkStatus.Done };

        await Should.ThrowAsync<ValidationException>(() => update.Handle(complete, CancellationToken.None));
        await update.Handle(complete with { Id = prerequisite, Title = "First" }, CancellationToken.None);
        (await update.Handle(complete, CancellationToken.None)).ShouldBeTrue();
    }
}
