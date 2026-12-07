using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Tags.Commands.Delete;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Tags.Commands.Delete;

public class DeleteTagCommandHandlerTests
{
    private Mock<DbSet<Tag>> _tags = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private DeleteTagCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _tags = new Mock<DbSet<Tag>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Tags).Returns(_tags.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new DeleteTagCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingTag_RemovesAndSaves()
    {
        var tag = new Tag { Id = 5 };
        _tags
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Tag?>(tag));

        var deleted = await _handler.Handle(new DeleteTagCommand { Id = 5 }, CancellationToken.None);

        deleted.ShouldBeTrue();
        _tags.Verify(d => d.Remove(tag), Times.Once);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingTag_ThrowsNotFound()
    {
        _tags
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Tag?>((Tag?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(new DeleteTagCommand { Id = 5 }, CancellationToken.None));

        _tags.Verify(d => d.Remove(It.IsAny<Tag>()), Times.Never);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
