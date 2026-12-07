using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Notifications.Commands.Create;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Notifications.Commands.Create;

public class CreateNotificationCommandHandlerTests
{
    private Mock<DbSet<Notification>> _notifications = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private CreateNotificationCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _notifications = new Mock<DbSet<Notification>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Notifications).Returns(_notifications.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new CreateNotificationCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ValidCommand_AddsUnreadNotificationAndSaves()
    {
        Notification? added = null;
        _notifications
            .Setup(d => d.Add(It.IsAny<Notification>()))
            .Callback<Notification>(notification => added = notification);

        var before = DateTimeOffset.UtcNow;
        await _handler.Handle(
            new CreateNotificationCommand { UserId = 1, Type = " task_assigned " },
            CancellationToken.None);

        added.ShouldNotBeNull();
        added.UserId.ShouldBe(1);
        added.Type.ShouldBe("task_assigned");
        added.IsRead.ShouldBeFalse();
        added.CreatedAt.ShouldBeGreaterThanOrEqualTo(before);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
