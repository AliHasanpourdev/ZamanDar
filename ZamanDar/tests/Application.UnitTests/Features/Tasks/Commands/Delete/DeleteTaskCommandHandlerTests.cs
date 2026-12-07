using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Tasks.Commands.Delete;
using TaskEntity = ZamanDar.Domain.Entities.Task;

namespace ZamanDar.Application.UnitTests.Features.Tasks.Commands.Delete;

public class DeleteTaskCommandHandlerTests
{
    private Mock<DbSet<TaskEntity>> _tasks = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private DeleteTaskCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _tasks = new Mock<DbSet<TaskEntity>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Tasks).Returns(_tasks.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new DeleteTaskCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingTask_RemovesAndSaves()
    {
        var task = new TaskEntity { Id = 5 };
        _tasks
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<TaskEntity?>(task));

        var deleted = await _handler.Handle(new DeleteTaskCommand { Id = 5 }, CancellationToken.None);

        deleted.ShouldBeTrue();
        _tasks.Verify(d => d.Remove(task), Times.Once);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingTask_ThrowsNotFound()
    {
        _tasks
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<TaskEntity?>((TaskEntity?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(new DeleteTaskCommand { Id = 5 }, CancellationToken.None));

        _tasks.Verify(d => d.Remove(It.IsAny<TaskEntity>()), Times.Never);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
