using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Comments.Queries.GetAll;
using ZamanDar.Application.UnitTests.Common;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Comments.Queries.GetAll;

public class GetAllCommentsQueryHandlerTests
{
    [Test]
    public async Task Handle_ExistingComment_ReturnsMappedDto()
    {
        await using var context = TestApplicationDbContext.Create();
        context.Comments.Add(new Comment { Id = 1, TaskId = 2, AuthorId = 3, Body = "Body" });
        await context.SaveChangesAsync();
        var handler = new GetAllCommentsQueryHandler(context);

        var result = await handler.Handle(new GetAllCommentsQuery(), CancellationToken.None);

        result.ShouldHaveSingleItem();
        result[0].Id.ShouldBe(1);
        result[0].TaskId.ShouldBe(2);
        result[0].AuthorId.ShouldBe(3);
        result[0].Body.ShouldBe("Body");
    }

    [Test]
    public async Task Handle_NoComments_ReturnsEmptyList()
    {
        await using var context = TestApplicationDbContext.Create();
        var handler = new GetAllCommentsQueryHandler(context);

        var result = await handler.Handle(new GetAllCommentsQuery(), CancellationToken.None);

        result.ShouldBeEmpty();
    }
}
