using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.UserSettings.Commands.Update;
using UserSettingsEntity = ZamanDar.Domain.Entities.UserSettings;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.UserSettings.Commands.Update;

public class UpdateUserSettingsCommandHandlerTests
{
    private Mock<DbSet<UserSettingsEntity>> _userSettings = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private UpdateUserSettingsCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _userSettings = new Mock<DbSet<UserSettingsEntity>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.UserSettings).Returns(_userSettings.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new UpdateUserSettingsCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingSettings_UpdatesAndSaves()
    {
        var settings = new UserSettingsEntity { UserId = 7, DefaultView = "list" };
        _userSettings
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<UserSettingsEntity?>(settings));

        var updated = await _handler.Handle(
            new UpdateUserSettingsCommand
            {
                UserId = 7,
                DefaultView = "kanban",
                WeekStart = 1,
                Theme = "dark",
                NotificationsEnabled = false,
            },
            CancellationToken.None);

        updated.ShouldBeTrue();
        settings.DefaultView.ShouldBe("kanban");
        settings.WeekStart.ShouldBe((short)1);
        settings.Theme.ShouldBe("dark");
        settings.NotificationsEnabled.ShouldBeFalse();
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingSettings_ThrowsNotFound()
    {
        _userSettings
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<UserSettingsEntity?>((UserSettingsEntity?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(new UpdateUserSettingsCommand { UserId = 7 }, CancellationToken.None));

        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
