using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Attachments.Commands.Update;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Attachments.Commands.Update;

public class UpdateAttachmentCommandHandlerTests
{
    private Mock<DbSet<Attachment>> _attachments = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private UpdateAttachmentCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _attachments = new Mock<DbSet<Attachment>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Attachments).Returns(_attachments.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new UpdateAttachmentCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingAttachment_UpdatesAndSaves()
    {
        var attachment = new Attachment { Id = 5, FileName = "old.png" };
        _attachments
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Attachment?>(attachment));

        var updated = await _handler.Handle(
            new UpdateAttachmentCommand
            {
                Id = 5,
                FileName = " new.png ",
                FileUrl = "https://example.com/new.png",
                MimeType = "image/png",
                SizeBytes = 10,
            },
            CancellationToken.None);

        updated.ShouldBeTrue();
        attachment.FileName.ShouldBe("new.png");
        attachment.FileUrl.ShouldBe("https://example.com/new.png");
        attachment.MimeType.ShouldBe("image/png");
        attachment.SizeBytes.ShouldBe(10);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingAttachment_ThrowsNotFound()
    {
        _attachments
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Attachment?>((Attachment?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(
                new UpdateAttachmentCommand { Id = 5, FileName = "f", FileUrl = "u" },
                CancellationToken.None));

        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
