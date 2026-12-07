using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Reminders.Commands.Create;
using ZamanDar.Domain.Entities;
using ZamanDar.Domain.Enums;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Reminders.Commands.Create;

public class CreateReminderCommandHandlerTests
{
    private Mock<DbSet<Reminder>> _reminders = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private CreateReminderCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _reminders = new Mock<DbSet<Reminder>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Reminders).Returns(_reminders.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new CreateReminderCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ValidCommand_AddsPendingReminderAndSaves()
    {
        Reminder? added = null;
        _reminders.Setup(d => d.Add(It.IsAny<Reminder>())).Callback<Reminder>(reminder => added = reminder);
        var remindAt = DateTimeOffset.UtcNow.AddHours(2);

        await _handler.Handle(
            new CreateReminderCommand { TaskId = 1, RemindAt = remindAt, Channel = ReminderChannel.Email },
            CancellationToken.None);

        added.ShouldNotBeNull();
        added.TaskId.ShouldBe(1);
        added.RemindAt.ShouldBe(remindAt);
        added.Channel.ShouldBe(ReminderChannel.Email);
        added.IsSent.ShouldBeFalse();
        added.SentAt.ShouldBeNull();
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
