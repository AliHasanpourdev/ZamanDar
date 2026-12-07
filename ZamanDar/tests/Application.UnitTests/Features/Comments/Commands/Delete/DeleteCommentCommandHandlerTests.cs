using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Comments.Commands.Delete;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Comments.Commands.Delete;

public class DeleteCommentCommandHandlerTests
{
    private Mock<DbSet<Comment>> _comments = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private DeleteCommentCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _comments = new Mock<DbSet<Comment>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Comments).Returns(_comments.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new DeleteCommentCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingComment_RemovesAndSaves()
    {
        var comment = new Comment { Id = 5 };
        _comments
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Comment?>(comment));

        var deleted = await _handler.Handle(new DeleteCommentCommand { Id = 5 }, CancellationToken.None);

        deleted.ShouldBeTrue();
        _comments.Verify(d => d.Remove(comment), Times.Once);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingComment_ThrowsNotFound()
    {
        _comments
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Comment?>((Comment?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(new DeleteCommentCommand { Id = 5 }, CancellationToken.None));

        _comments.Verify(d => d.Remove(It.IsAny<Comment>()), Times.Never);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
