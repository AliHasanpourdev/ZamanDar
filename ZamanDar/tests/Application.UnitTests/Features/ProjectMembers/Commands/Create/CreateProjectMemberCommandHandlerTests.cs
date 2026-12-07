using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.ProjectMembers.Commands.Create;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;
using ZamanDar.Domain.Enums;

namespace ZamanDar.Application.UnitTests.Features.ProjectMembers.Commands.Create;

public class CreateProjectMemberCommandHandlerTests
{
    private Mock<DbSet<ProjectMember>> _projectMembers = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private CreateProjectMemberCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _projectMembers = new Mock<DbSet<ProjectMember>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.ProjectMembers).Returns(_projectMembers.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new CreateProjectMemberCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ValidCommand_AddsMemberAndReturnsTrue()
    {
        ProjectMember? added = null;
        _projectMembers
            .Setup(d => d.Add(It.IsAny<ProjectMember>()))
            .Callback<ProjectMember>(member => added = member);

        var created = await _handler.Handle(
            new CreateProjectMemberCommand { ProjectId = 1, UserId = 2, Role = ProjectRole.Viewer },
            CancellationToken.None);

        created.ShouldBeTrue();
        added.ShouldNotBeNull();
        added.ProjectId.ShouldBe(1);
        added.UserId.ShouldBe(2);
        added.Role.ShouldBe(ProjectRole.Viewer);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
