using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Projects.Queries.GetAll;
using ZamanDar.Application.UnitTests.Common;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Projects.Queries.GetAll;

public class GetAllProjectsQueryHandlerTests
{
    [Test]
    public async Task Handle_ExistingProject_ReturnsMappedDto()
    {
        await using var context = TestApplicationDbContext.Create();
        context.Projects.Add(new Project { Id = 1, OwnerId = 2, Name = "Project" });
        await context.SaveChangesAsync();
        var handler = new GetAllProjectsQueryHandler(context);

        var result = await handler.Handle(new GetAllProjectsQuery(), CancellationToken.None);

        result.ShouldHaveSingleItem();
        result[0].Id.ShouldBe(1);
        result[0].OwnerId.ShouldBe(2);
        result[0].Name.ShouldBe("Project");
    }

    [Test]
    public async Task Handle_NoProjects_ReturnsEmptyList()
    {
        await using var context = TestApplicationDbContext.Create();
        var handler = new GetAllProjectsQueryHandler(context);

        var result = await handler.Handle(new GetAllProjectsQuery(), CancellationToken.None);

        result.ShouldBeEmpty();
    }
}
