using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Reminders.Commands.Delete;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Reminders.Commands.Delete;

public class DeleteReminderCommandHandlerTests
{
    private Mock<DbSet<Reminder>> _reminders = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private DeleteReminderCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _reminders = new Mock<DbSet<Reminder>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Reminders).Returns(_reminders.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new DeleteReminderCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingReminder_RemovesAndSaves()
    {
        var reminder = new Reminder { Id = 5 };
        _reminders
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Reminder?>(reminder));

        var deleted = await _handler.Handle(new DeleteReminderCommand { Id = 5 }, CancellationToken.None);

        deleted.ShouldBeTrue();
        _reminders.Verify(d => d.Remove(reminder), Times.Once);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingReminder_ThrowsNotFound()
    {
        _reminders
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Reminder?>((Reminder?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(new DeleteReminderCommand { Id = 5 }, CancellationToken.None));

        _reminders.Verify(d => d.Remove(It.IsAny<Reminder>()), Times.Never);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
