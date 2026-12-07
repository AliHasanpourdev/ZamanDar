using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Tasks.Commands.Update;
using TaskEntity = ZamanDar.Domain.Entities.Task;
using TaskStatus = ZamanDar.Domain.Enums.TaskStatus;

namespace ZamanDar.Application.UnitTests.Features.Tasks.Commands.Update;

public class UpdateTaskCommandHandlerTests
{
    private Mock<DbSet<TaskEntity>> _tasks = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private UpdateTaskCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _tasks = new Mock<DbSet<TaskEntity>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Tasks).Returns(_tasks.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new UpdateTaskCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingTask_UpdatesFieldsAndSaves()
    {
        var task = new TaskEntity { Id = 5, Title = "old" };
        _tasks
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<TaskEntity?>(task));

        var before = DateTimeOffset.UtcNow;
        var updated = await _handler.Handle(
            new UpdateTaskCommand
            {
                Id = 5,
                Title = " New ",
                Status = TaskStatus.InProgress,
                Priority = 1,
            },
            CancellationToken.None);

        updated.ShouldBeTrue();
        task.Title.ShouldBe("New");
        task.Status.ShouldBe(TaskStatus.InProgress);
        task.Priority.ShouldBe((short)1);
        task.UpdatedAt.ShouldBeGreaterThanOrEqualTo(before);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingTask_ThrowsNotFound()
    {
        _tasks
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<TaskEntity?>((TaskEntity?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(
                new UpdateTaskCommand { Id = 5, Title = "New" },
                CancellationToken.None));

        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
