using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Tags.Commands.Update;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Tags.Commands.Update;

public class UpdateTagCommandHandlerTests
{
    private Mock<DbSet<Tag>> _tags = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private UpdateTagCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _tags = new Mock<DbSet<Tag>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Tags).Returns(_tags.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new UpdateTagCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingTag_UpdatesAndSaves()
    {
        var tag = new Tag { Id = 5, Name = "old" };
        _tags
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Tag?>(tag));

        var updated = await _handler.Handle(
            new UpdateTagCommand { Id = 5, Name = " new ", Color = "#0000FF" },
            CancellationToken.None);

        updated.ShouldBeTrue();
        tag.Name.ShouldBe("new");
        tag.Color.ShouldBe("#0000FF");
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingTag_ThrowsNotFound()
    {
        _tags
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Tag?>((Tag?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(new UpdateTagCommand { Id = 5, Name = "new" }, CancellationToken.None));

        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
