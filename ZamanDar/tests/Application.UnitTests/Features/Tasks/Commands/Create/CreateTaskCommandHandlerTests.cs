using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Tasks.Commands.Create;
using TaskEntity = ZamanDar.Domain.Entities.Task;

namespace ZamanDar.Application.UnitTests.Features.Tasks.Commands.Create;

public class CreateTaskCommandHandlerTests
{
    private Mock<DbSet<TaskEntity>> _tasks = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private CreateTaskCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _tasks = new Mock<DbSet<TaskEntity>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Tasks).Returns(_tasks.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new CreateTaskCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ValidCommand_AddsTrimmedTaskAndSaves()
    {
        TaskEntity? added = null;
        _tasks.Setup(d => d.Add(It.IsAny<TaskEntity>())).Callback<TaskEntity>(task => added = task);

        var before = DateTimeOffset.UtcNow;
        await _handler.Handle(
            new CreateTaskCommand
            {
                ProjectId = 1,
                CreatorId = 2,
                Title = " Task ",
                Priority = 3,
            },
            CancellationToken.None);

        added.ShouldNotBeNull();
        added.ProjectId.ShouldBe(1);
        added.CreatorId.ShouldBe(2);
        added.Title.ShouldBe("Task");
        added.Priority.ShouldBe((short)3);
        added.CreatedAt.ShouldBeGreaterThanOrEqualTo(before);
        added.UpdatedAt.ShouldBe(added.CreatedAt);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_SubtaskWithReminder_StoresParentColorAndReminder()
    {
        TaskEntity? added = null;
        _tasks.Setup(tasks => tasks.Add(It.IsAny<TaskEntity>())).Callback<TaskEntity>(task => added = task);
        var remindAt = new DateTimeOffset(2027, 1, 1, 10, 0, 0, TimeSpan.Zero);

        await _handler.Handle(new CreateTaskCommand
        {
            ProjectId = 1, CreatorId = 2, ParentTaskId = 3,
            Title = "Subtask", Color = "#ee8844", RemindAt = remindAt
        }, CancellationToken.None);

        added.ShouldNotBeNull();
        added.ParentTaskId.ShouldBe(3);
        added.Color.ShouldBe("#ee8844");
        added.Reminders.Single().RemindAt.ShouldBe(remindAt);
        added.Reminders.Single().IsSent.ShouldBeFalse();
    }
}
