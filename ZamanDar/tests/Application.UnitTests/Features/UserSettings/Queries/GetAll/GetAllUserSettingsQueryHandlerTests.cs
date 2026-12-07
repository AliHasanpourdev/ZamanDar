using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.UserSettings.Queries.GetAll;
using ZamanDar.Application.UnitTests.Common;
using UserSettingsEntity = ZamanDar.Domain.Entities.UserSettings;

namespace ZamanDar.Application.UnitTests.Features.UserSettings.Queries.GetAll;

public class GetAllUserSettingsQueryHandlerTests
{
    [Test]
    public async Task Handle_ExistingSettings_ReturnsMappedDto()
    {
        await using var context = TestApplicationDbContext.Create();
        context.UserSettings.Add(new UserSettingsEntity
        {
            UserId = 7,
            DefaultView = "kanban",
            WeekStart = 1,
            Theme = "dark",
            NotificationsEnabled = false,
        });
        await context.SaveChangesAsync();
        var handler = new GetAllUserSettingsQueryHandler(context);

        var result = await handler.Handle(new GetAllUserSettingsQuery(), CancellationToken.None);

        result.ShouldHaveSingleItem();
        result[0].UserId.ShouldBe(7);
        result[0].DefaultView.ShouldBe("kanban");
        result[0].WeekStart.ShouldBe((short)1);
        result[0].Theme.ShouldBe("dark");
        result[0].NotificationsEnabled.ShouldBeFalse();
    }

    [Test]
    public async Task Handle_NoSettings_ReturnsEmptyList()
    {
        await using var context = TestApplicationDbContext.Create();
        var handler = new GetAllUserSettingsQueryHandler(context);

        var result = await handler.Handle(new GetAllUserSettingsQuery(), CancellationToken.None);

        result.ShouldBeEmpty();
    }
}
