using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Notifications.Commands.Delete;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Notifications.Commands.Delete;

public class DeleteNotificationCommandHandlerTests
{
    private Mock<DbSet<Notification>> _notifications = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private DeleteNotificationCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _notifications = new Mock<DbSet<Notification>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Notifications).Returns(_notifications.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new DeleteNotificationCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingNotification_RemovesAndSaves()
    {
        var notification = new Notification { Id = 5 };
        _notifications
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Notification?>(notification));

        var deleted = await _handler.Handle(new DeleteNotificationCommand { Id = 5 }, CancellationToken.None);

        deleted.ShouldBeTrue();
        _notifications.Verify(d => d.Remove(notification), Times.Once);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingNotification_ThrowsNotFound()
    {
        _notifications
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Notification?>((Notification?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(new DeleteNotificationCommand { Id = 5 }, CancellationToken.None));

        _notifications.Verify(d => d.Remove(It.IsAny<Notification>()), Times.Never);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
