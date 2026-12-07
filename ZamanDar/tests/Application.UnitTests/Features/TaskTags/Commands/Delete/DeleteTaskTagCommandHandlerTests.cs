using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.TaskTags.Commands.Delete;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.TaskTags.Commands.Delete;

public class DeleteTaskTagCommandHandlerTests
{
    private Mock<DbSet<TaskTag>> _taskTags = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private DeleteTaskTagCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _taskTags = new Mock<DbSet<TaskTag>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.TaskTags).Returns(_taskTags.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new DeleteTaskTagCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingTaskTag_RemovesAndSaves()
    {
        var taskTag = new TaskTag { TaskId = 1, TagId = 2 };
        _taskTags
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<TaskTag?>(taskTag));

        var deleted = await _handler.Handle(
            new DeleteTaskTagCommand { TaskId = 1, TagId = 2 },
            CancellationToken.None);

        deleted.ShouldBeTrue();
        _taskTags.Verify(d => d.Remove(taskTag), Times.Once);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingTaskTag_ThrowsNotFound()
    {
        _taskTags
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<TaskTag?>((TaskTag?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(
                new DeleteTaskTagCommand { TaskId = 1, TagId = 2 },
                CancellationToken.None));

        _taskTags.Verify(d => d.Remove(It.IsAny<TaskTag>()), Times.Never);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
