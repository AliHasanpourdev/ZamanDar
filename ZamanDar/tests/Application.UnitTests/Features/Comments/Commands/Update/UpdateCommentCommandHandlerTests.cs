using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Comments.Commands.Update;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Comments.Commands.Update;

public class UpdateCommentCommandHandlerTests
{
    private Mock<DbSet<Comment>> _comments = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private UpdateCommentCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _comments = new Mock<DbSet<Comment>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Comments).Returns(_comments.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new UpdateCommentCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingComment_UpdatesBodyAndSaves()
    {
        var comment = new Comment { Id = 5, Body = "old" };
        _comments
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Comment?>(comment));

        var before = DateTimeOffset.UtcNow;
        var updated = await _handler.Handle(
            new UpdateCommentCommand { Id = 5, Body = "new body" },
            CancellationToken.None);

        updated.ShouldBeTrue();
        comment.Body.ShouldBe("new body");
        comment.UpdatedAt.ShouldBeGreaterThanOrEqualTo(before);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingComment_ThrowsNotFound()
    {
        _comments
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Comment?>((Comment?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(new UpdateCommentCommand { Id = 5, Body = "body" }, CancellationToken.None));

        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
