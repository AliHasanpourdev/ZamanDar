using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Tags.Queries.GetAll;
using ZamanDar.Application.UnitTests.Common;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Tags.Queries.GetAll;

public class GetAllTagsQueryHandlerTests
{
    [Test]
    public async Task Handle_ExistingTag_ReturnsMappedDto()
    {
        await using var context = TestApplicationDbContext.Create();
        context.Tags.Add(new Tag { Id = 1, UserId = 2, Name = "Tag", Color = "#FF0000" });
        await context.SaveChangesAsync();
        var handler = new GetAllTagsQueryHandler(context);

        var result = await handler.Handle(new GetAllTagsQuery(), CancellationToken.None);

        result.ShouldHaveSingleItem();
        result[0].Id.ShouldBe(1);
        result[0].UserId.ShouldBe(2);
        result[0].Name.ShouldBe("Tag");
        result[0].Color.ShouldBe("#FF0000");
    }

    [Test]
    public async Task Handle_NoTags_ReturnsEmptyList()
    {
        await using var context = TestApplicationDbContext.Create();
        var handler = new GetAllTagsQueryHandler(context);

        var result = await handler.Handle(new GetAllTagsQuery(), CancellationToken.None);

        result.ShouldBeEmpty();
    }
}
