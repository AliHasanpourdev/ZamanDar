using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Attachments.Queries.GetAll;
using ZamanDar.Application.UnitTests.Common;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Attachments.Queries.GetAll;

public class GetAllAttachmentsQueryHandlerTests
{
    [Test]
    public async Task Handle_ExistingAttachment_ReturnsMappedDto()
    {
        await using var context = TestApplicationDbContext.Create();
        context.Attachments.Add(new Attachment
        {
            Id = 1,
            TaskId = 2,
            UploadedBy = 3,
            FileName = "file.png",
            FileUrl = "https://example.com/file.png",
            MimeType = "image/png",
            SizeBytes = 10,
        });
        await context.SaveChangesAsync();
        var handler = new GetAllAttachmentsQueryHandler(context);

        var result = await handler.Handle(new GetAllAttachmentsQuery(), CancellationToken.None);

        result.ShouldHaveSingleItem();
        result[0].Id.ShouldBe(1);
        result[0].TaskId.ShouldBe(2);
        result[0].FileName.ShouldBe("file.png");
        result[0].SizeBytes.ShouldBe(10);
    }

    [Test]
    public async Task Handle_NoAttachments_ReturnsEmptyList()
    {
        await using var context = TestApplicationDbContext.Create();
        var handler = new GetAllAttachmentsQueryHandler(context);

        var result = await handler.Handle(new GetAllAttachmentsQuery(), CancellationToken.None);

        result.ShouldBeEmpty();
    }
}
