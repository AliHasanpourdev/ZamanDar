using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Projects.Commands.Create;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Projects.Commands.Create;

public class CreateProjectCommandHandlerTests
{
    private Mock<DbSet<Project>> _projects = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private CreateProjectCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _projects = new Mock<DbSet<Project>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Projects).Returns(_projects.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new CreateProjectCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ValidCommand_AddsTrimmedProjectAndSaves()
    {
        Project? added = null;
        _projects.Setup(d => d.Add(It.IsAny<Project>())).Callback<Project>(project => added = project);

        var before = DateTimeOffset.UtcNow;
        await _handler.Handle(
            new CreateProjectCommand { OwnerId = 1, Name = " Project " },
            CancellationToken.None);

        added.ShouldNotBeNull();
        added.OwnerId.ShouldBe(1);
        added.Name.ShouldBe("Project");
        added.CreatedAt.ShouldBeGreaterThanOrEqualTo(before);
        added.UpdatedAt.ShouldBe(added.CreatedAt);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
