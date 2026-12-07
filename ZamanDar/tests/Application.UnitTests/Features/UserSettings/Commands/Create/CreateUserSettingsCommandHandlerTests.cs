using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.UserSettings.Commands.Create;
using UserSettingsEntity = ZamanDar.Domain.Entities.UserSettings;

namespace ZamanDar.Application.UnitTests.Features.UserSettings.Commands.Create;

public class CreateUserSettingsCommandHandlerTests
{
    private Mock<DbSet<UserSettingsEntity>> _userSettings = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private CreateUserSettingsCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _userSettings = new Mock<DbSet<UserSettingsEntity>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.UserSettings).Returns(_userSettings.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new CreateUserSettingsCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ValidCommand_AddsSettingsAndReturnsUserId()
    {
        UserSettingsEntity? added = null;
        _userSettings
            .Setup(d => d.Add(It.IsAny<UserSettingsEntity>()))
            .Callback<UserSettingsEntity>(settings => added = settings);

        var id = await _handler.Handle(
            new CreateUserSettingsCommand { UserId = 7, WeekStart = 1 },
            CancellationToken.None);

        id.ShouldBe(7);
        added.ShouldNotBeNull();
        added.UserId.ShouldBe(7);
        added.DefaultView.ShouldBe("list");
        added.Theme.ShouldBe("system");
        added.WeekStart.ShouldBe((short)1);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
