using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ZamanDar.Domain.Entities;
using ZamanDar.Domain.Enums;
using ZamanDar.Infrastructure.Data;
using TaskEntity = ZamanDar.Domain.Entities.Task;
using TaskStatus = ZamanDar.Domain.Enums.TaskStatus;

namespace ZamanDar.Application.FunctionalTests.Infrastructure;

/// <summary>
/// Verifies the EF Core model against a real PostgreSQL database: enum round-trips,
/// generated identities, server defaults and the cascade rules of the schema.
/// </summary>
public class DatabaseModelTests : TestBase
{
    [Test]
    public async System.Threading.Tasks.Task ShouldPersistEnumsRelationshipsAndCascades()
    {
        var userId = int.Parse(await TestApp.RunAsDefaultUserAsync());

        using var scope = FunctionalTestSetup.ScopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var project = new Project { OwnerId = userId, Name = "Model verification" };
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        project.Id.ShouldBeGreaterThan(0);
        project.CreatedAt.ShouldBeGreaterThan(DateTimeOffset.MinValue);

        db.ProjectMembers.Add(new ProjectMember { ProjectId = project.Id, UserId = userId, Role = ProjectRole.Viewer });

        var parent = new TaskEntity
        {
            ProjectId = project.Id,
            CreatorId = userId,
            Title = "Parent task",
            Status = TaskStatus.InProgress,
            DueAt = DateTimeOffset.UtcNow.AddDays(1)
        };
        db.Tasks.Add(parent);
        await db.SaveChangesAsync();

        db.Tasks.Add(new TaskEntity { ProjectId = project.Id, CreatorId = userId, ParentTaskId = parent.Id, Title = "Child task" });
        db.Reminders.Add(new Reminder { TaskId = parent.Id, RemindAt = DateTimeOffset.UtcNow.AddHours(1), Channel = ReminderChannel.Email });
        db.Comments.Add(new Comment { TaskId = parent.Id, AuthorId = userId, Body = "Looks good" });
        db.Attachments.Add(new Attachment { TaskId = parent.Id, UploadedBy = userId, FileName = "a.txt", FileUrl = "https://example.test/a.txt" });

        var tag = new Tag { UserId = userId, Name = "design" };
        db.Tags.Add(tag);
        await db.SaveChangesAsync();

        db.TaskTags.Add(new TaskTag { TaskId = parent.Id, TagId = tag.Id });
        await db.SaveChangesAsync();

        // Enum round-trips and self-reference
        (await db.Tasks.AsNoTracking().SingleAsync(t => t.Id == parent.Id)).Status.ShouldBe(TaskStatus.InProgress);
        (await db.Tasks.CountAsync(t => t.ParentTaskId == parent.Id)).ShouldBe(1);
        (await db.Reminders.AsNoTracking().SingleAsync()).Channel.ShouldBe(ReminderChannel.Email);
        (await db.ProjectMembers.AsNoTracking().SingleAsync()).Role.ShouldBe(ProjectRole.Viewer);

        // Deleting the project cascades to tasks, members, tags join, reminders, comments and attachments
        db.Projects.Remove(project);
        await db.SaveChangesAsync();

        (await db.Tasks.CountAsync()).ShouldBe(0);
        (await db.ProjectMembers.CountAsync()).ShouldBe(0);
        (await db.TaskTags.CountAsync()).ShouldBe(0);
        (await db.Reminders.CountAsync()).ShouldBe(0);
        (await db.Comments.CountAsync()).ShouldBe(0);
        (await db.Attachments.CountAsync()).ShouldBe(0);
        (await db.Tags.CountAsync()).ShouldBe(1);
    }
}
