using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Attachments.Commands.Create;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Attachments.Commands.Create;

public class CreateAttachmentCommandHandlerTests
{
    private Mock<DbSet<Attachment>> _attachments = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private CreateAttachmentCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _attachments = new Mock<DbSet<Attachment>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Attachments).Returns(_attachments.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new CreateAttachmentCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ValidCommand_AddsTrimmedAttachmentAndSaves()
    {
        Attachment? added = null;
        _attachments
            .Setup(d => d.Add(It.IsAny<Attachment>()))
            .Callback<Attachment>(attachment => added = attachment);

        var before = DateTimeOffset.UtcNow;
        await _handler.Handle(
            new CreateAttachmentCommand
            {
                TaskId = 1,
                UploadedBy = 2,
                FileName = " file.png ",
                FileUrl = "https://example.com/file.png",
            },
            CancellationToken.None);

        added.ShouldNotBeNull();
        added.TaskId.ShouldBe(1);
        added.UploadedBy.ShouldBe(2);
        added.FileName.ShouldBe("file.png");
        added.CreatedAt.ShouldBeGreaterThanOrEqualTo(before);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
