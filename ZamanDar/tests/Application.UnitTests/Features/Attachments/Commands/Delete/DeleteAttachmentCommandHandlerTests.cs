using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Attachments.Commands.Delete;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Attachments.Commands.Delete;

public class DeleteAttachmentCommandHandlerTests
{
    private Mock<DbSet<Attachment>> _attachments = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private DeleteAttachmentCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _attachments = new Mock<DbSet<Attachment>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Attachments).Returns(_attachments.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new DeleteAttachmentCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingAttachment_RemovesAndSaves()
    {
        var attachment = new Attachment { Id = 5 };
        _attachments
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Attachment?>(attachment));

        var deleted = await _handler.Handle(new DeleteAttachmentCommand { Id = 5 }, CancellationToken.None);

        deleted.ShouldBeTrue();
        _attachments.Verify(d => d.Remove(attachment), Times.Once);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingAttachment_ThrowsNotFound()
    {
        _attachments
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Attachment?>((Attachment?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(new DeleteAttachmentCommand { Id = 5 }, CancellationToken.None));

        _attachments.Verify(d => d.Remove(It.IsAny<Attachment>()), Times.Never);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
