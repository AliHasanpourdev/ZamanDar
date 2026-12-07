using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Reminders.Commands.Update;
using ZamanDar.Domain.Entities;
using ZamanDar.Domain.Enums;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Reminders.Commands.Update;

public class UpdateReminderCommandHandlerTests
{
    private Mock<DbSet<Reminder>> _reminders = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private UpdateReminderCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _reminders = new Mock<DbSet<Reminder>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Reminders).Returns(_reminders.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new UpdateReminderCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingReminder_UpdatesAndSaves()
    {
        var reminder = new Reminder { Id = 5, Channel = ReminderChannel.Push };
        _reminders
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Reminder?>(reminder));
        var remindAt = DateTimeOffset.UtcNow.AddDays(1);

        var updated = await _handler.Handle(
            new UpdateReminderCommand { Id = 5, RemindAt = remindAt, Channel = ReminderChannel.Sms },
            CancellationToken.None);

        updated.ShouldBeTrue();
        reminder.RemindAt.ShouldBe(remindAt);
        reminder.Channel.ShouldBe(ReminderChannel.Sms);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingReminder_ThrowsNotFound()
    {
        _reminders
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Reminder?>((Reminder?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(
                new UpdateReminderCommand { Id = 5, RemindAt = DateTimeOffset.UtcNow },
                CancellationToken.None));

        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
