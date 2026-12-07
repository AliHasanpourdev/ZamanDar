using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.TaskTags.Commands.Create;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.TaskTags.Commands.Create;

public class CreateTaskTagCommandHandlerTests
{
    private Mock<DbSet<TaskTag>> _taskTags = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private CreateTaskTagCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _taskTags = new Mock<DbSet<TaskTag>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.TaskTags).Returns(_taskTags.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new CreateTaskTagCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ValidCommand_AddsTaskTagAndReturnsTrue()
    {
        TaskTag? added = null;
        _taskTags.Setup(d => d.Add(It.IsAny<TaskTag>())).Callback<TaskTag>(taskTag => added = taskTag);

        var created = await _handler.Handle(
            new CreateTaskTagCommand { TaskId = 1, TagId = 2 },
            CancellationToken.None);

        created.ShouldBeTrue();
        added.ShouldNotBeNull();
        added.TaskId.ShouldBe(1);
        added.TagId.ShouldBe(2);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
