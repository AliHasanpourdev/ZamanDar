using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Projects.Commands.Delete;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Projects.Commands.Delete;

public class DeleteProjectCommandHandlerTests
{
    private Mock<DbSet<Project>> _projects = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private DeleteProjectCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _projects = new Mock<DbSet<Project>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Projects).Returns(_projects.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new DeleteProjectCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingProject_RemovesAndSaves()
    {
        var project = new Project { Id = 5 };
        _projects
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Project?>(project));

        var deleted = await _handler.Handle(new DeleteProjectCommand { Id = 5 }, CancellationToken.None);

        deleted.ShouldBeTrue();
        _projects.Verify(d => d.Remove(project), Times.Once);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingProject_ThrowsNotFound()
    {
        _projects
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Project?>((Project?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(new DeleteProjectCommand { Id = 5 }, CancellationToken.None));

        _projects.Verify(d => d.Remove(It.IsAny<Project>()), Times.Never);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
