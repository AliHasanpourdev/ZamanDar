using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Projects.Commands.Update;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Projects.Commands.Update;

public class UpdateProjectCommandHandlerTests
{
    private Mock<DbSet<Project>> _projects = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private UpdateProjectCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _projects = new Mock<DbSet<Project>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Projects).Returns(_projects.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new UpdateProjectCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingProject_UpdatesAndSaves()
    {
        var project = new Project { Id = 5, Name = "old" };
        _projects
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Project?>(project));

        var before = DateTimeOffset.UtcNow;
        var updated = await _handler.Handle(
            new UpdateProjectCommand { Id = 5, Name = " New ", Description = "desc", Color = "#00FF00" },
            CancellationToken.None);

        updated.ShouldBeTrue();
        project.Name.ShouldBe("New");
        project.Description.ShouldBe("desc");
        project.Color.ShouldBe("#00FF00");
        project.UpdatedAt.ShouldBeGreaterThanOrEqualTo(before);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingProject_ThrowsNotFound()
    {
        _projects
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Project?>((Project?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(
                new UpdateProjectCommand { Id = 5, Name = "New" },
                CancellationToken.None));

        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
