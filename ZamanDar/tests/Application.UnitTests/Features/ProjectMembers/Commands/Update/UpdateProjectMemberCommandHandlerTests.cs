using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.ProjectMembers.Commands.Update;
using ZamanDar.Domain.Entities;
using ZamanDar.Domain.Enums;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.ProjectMembers.Commands.Update;

public class UpdateProjectMemberCommandHandlerTests
{
    private Mock<DbSet<ProjectMember>> _projectMembers = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private UpdateProjectMemberCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _projectMembers = new Mock<DbSet<ProjectMember>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.ProjectMembers).Returns(_projectMembers.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new UpdateProjectMemberCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingMember_UpdatesRoleAndSaves()
    {
        var member = new ProjectMember { ProjectId = 1, UserId = 2, Role = ProjectRole.Owner };
        _projectMembers
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<ProjectMember?>(member));

        var updated = await _handler.Handle(
            new UpdateProjectMemberCommand { ProjectId = 1, UserId = 2, Role = ProjectRole.Viewer },
            CancellationToken.None);

        updated.ShouldBeTrue();
        member.Role.ShouldBe(ProjectRole.Viewer);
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
                new UpdateProjectMemberCommand { ProjectId = 1, UserId = 2, Role = ProjectRole.Viewer },
                CancellationToken.None));

        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
