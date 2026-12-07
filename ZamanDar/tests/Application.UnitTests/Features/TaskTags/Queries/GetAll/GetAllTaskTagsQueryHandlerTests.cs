using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.TaskTags.Queries.GetAll;
using ZamanDar.Application.UnitTests.Common;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.TaskTags.Queries.GetAll;

public class GetAllTaskTagsQueryHandlerTests
{
    [Test]
    public async Task Handle_ExistingTaskTag_ReturnsMappedDto()
    {
        await using var context = TestApplicationDbContext.Create();
        context.TaskTags.Add(new TaskTag { TaskId = 1, TagId = 2 });
        await context.SaveChangesAsync();
        var handler = new GetAllTaskTagsQueryHandler(context);

        var result = await handler.Handle(new GetAllTaskTagsQuery(), CancellationToken.None);

        result.ShouldHaveSingleItem();
        result[0].TaskId.ShouldBe(1);
        result[0].TagId.ShouldBe(2);
    }

    [Test]
    public async Task Handle_NoTaskTags_ReturnsEmptyList()
    {
        await using var context = TestApplicationDbContext.Create();
        var handler = new GetAllTaskTagsQueryHandler(context);

        var result = await handler.Handle(new GetAllTaskTagsQuery(), CancellationToken.None);

        result.ShouldBeEmpty();
    }
}
