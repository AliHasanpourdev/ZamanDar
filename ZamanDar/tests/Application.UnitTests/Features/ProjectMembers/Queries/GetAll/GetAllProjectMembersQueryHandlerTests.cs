using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.ProjectMembers.Queries.GetAll;
using ZamanDar.Application.UnitTests.Common;
using ZamanDar.Domain.Entities;
using ZamanDar.Domain.Enums;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.ProjectMembers.Queries.GetAll;

public class GetAllProjectMembersQueryHandlerTests
{
    [Test]
    public async Task Handle_ExistingMember_ReturnsMappedDto()
    {
        await using var context = TestApplicationDbContext.Create();
        context.ProjectMembers.Add(new ProjectMember { ProjectId = 1, UserId = 2, Role = ProjectRole.Viewer });
        await context.SaveChangesAsync();
        var handler = new GetAllProjectMembersQueryHandler(context);

        var result = await handler.Handle(new GetAllProjectMembersQuery(), CancellationToken.None);

        result.ShouldHaveSingleItem();
        result[0].ProjectId.ShouldBe(1);
        result[0].UserId.ShouldBe(2);
        result[0].Role.ShouldBe(ProjectRole.Viewer);
    }

    [Test]
    public async Task Handle_NoMembers_ReturnsEmptyList()
    {
        await using var context = TestApplicationDbContext.Create();
        var handler = new GetAllProjectMembersQueryHandler(context);

        var result = await handler.Handle(new GetAllProjectMembersQuery(), CancellationToken.None);

        result.ShouldBeEmpty();
    }
}
