using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Comments.Commands.Create;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Comments.Commands.Create;

public class CreateCommentCommandHandlerTests
{
    private Mock<DbSet<Comment>> _comments = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private CreateCommentCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _comments = new Mock<DbSet<Comment>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Comments).Returns(_comments.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new CreateCommentCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ValidCommand_AddsCommentAndSaves()
    {
        Comment? added = null;
        _comments.Setup(d => d.Add(It.IsAny<Comment>())).Callback<Comment>(comment => added = comment);

        var before = DateTimeOffset.UtcNow;
        await _handler.Handle(
            new CreateCommentCommand { TaskId = 1, AuthorId = 2, Body = "Body" },
            CancellationToken.None);

        added.ShouldNotBeNull();
        added.TaskId.ShouldBe(1);
        added.AuthorId.ShouldBe(2);
        added.Body.ShouldBe("Body");
        added.CreatedAt.ShouldBeGreaterThanOrEqualTo(before);
        added.UpdatedAt.ShouldBe(added.CreatedAt);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
