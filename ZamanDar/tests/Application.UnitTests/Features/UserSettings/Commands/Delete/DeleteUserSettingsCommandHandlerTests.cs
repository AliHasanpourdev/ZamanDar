using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.UserSettings.Commands.Delete;
using UserSettingsEntity = ZamanDar.Domain.Entities.UserSettings;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.UserSettings.Commands.Delete;

public class DeleteUserSettingsCommandHandlerTests
{
    private Mock<DbSet<UserSettingsEntity>> _userSettings = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private DeleteUserSettingsCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _userSettings = new Mock<DbSet<UserSettingsEntity>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.UserSettings).Returns(_userSettings.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new DeleteUserSettingsCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ExistingSettings_RemovesAndSaves()
    {
        var settings = new UserSettingsEntity { UserId = 7 };
        _userSettings
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<UserSettingsEntity?>(settings));

        var deleted = await _handler.Handle(new DeleteUserSettingsCommand { UserId = 7 }, CancellationToken.None);

        deleted.ShouldBeTrue();
        _userSettings.Verify(d => d.Remove(settings), Times.Once);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_MissingSettings_ThrowsNotFound()
    {
        _userSettings
            .Setup(d => d.FindAsync(It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<UserSettingsEntity?>((UserSettingsEntity?)null));

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(new DeleteUserSettingsCommand { UserId = 7 }, CancellationToken.None));

        _userSettings.Verify(d => d.Remove(It.IsAny<UserSettingsEntity>()), Times.Never);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
