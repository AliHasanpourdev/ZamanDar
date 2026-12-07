using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.ProjectMembers.Commands.Delete;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.ProjectMembers.Commands.Delete;

public class DeleteProjectMemberCommandHandlerTests
{
    private Mock<DbSet<ProjectMember>> _projectMembers = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private DeleteProjectMemberCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _projectMembers = new Mock<DbSet<ProjectMember>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.ProjectMembers).Returns(_projectMembers.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new DeleteProjectMemberCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingMember_RemovesAndSaves()
    {
        var member = new ProjectMember { ProjectId = 1, UserId = 2 };
        _projectMembers
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<ProjectMember?>(member));

        var deleted = await _handler.Handle(
            new DeleteProjectMemberCommand { ProjectId = 1, UserId = 2 },
            CancellationToken.None);

        deleted.ShouldBeTrue();
        _projectMembers.Verify(d => d.Remove(member), Times.Once);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingMember_ThrowsNotFound()
    {
        _projectMembers
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<ProjectMember?>((ProjectMember?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(
                new DeleteProjectMemberCommand { ProjectId = 1, UserId = 2 },
                CancellationToken.None));

        _projectMembers.Verify(d => d.Remove(It.IsAny<ProjectMember>()), Times.Never);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
