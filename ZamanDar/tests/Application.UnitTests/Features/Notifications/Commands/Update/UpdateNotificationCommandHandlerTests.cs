using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Notifications.Commands.Update;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Notifications.Commands.Update;

public class UpdateNotificationCommandHandlerTests
{
    private Mock<DbSet<Notification>> _notifications = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private UpdateNotificationCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _notifications = new Mock<DbSet<Notification>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Notifications).Returns(_notifications.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new UpdateNotificationCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingNotification_UpdatesAndSaves()
    {
        var notification = new Notification { Id = 5, Type = "old", IsRead = false };
        _notifications
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Notification?>(notification));

        var updated = await _handler.Handle(
            new UpdateNotificationCommand { Id = 5, Type = " new ", Payload = "{}", IsRead = true },
            CancellationToken.None);

        updated.ShouldBeTrue();
        notification.Type.ShouldBe("new");
        notification.Payload.ShouldBe("{}");
        notification.IsRead.ShouldBeTrue();
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingNotification_ThrowsNotFound()
    {
        _notifications
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Notification?>((Notification?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(
                new UpdateNotificationCommand { Id = 5, Type = "type" },
                CancellationToken.None));

        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
