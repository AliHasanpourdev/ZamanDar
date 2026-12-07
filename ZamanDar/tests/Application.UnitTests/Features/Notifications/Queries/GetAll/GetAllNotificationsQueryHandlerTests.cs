using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Notifications.Queries.GetAll;
using ZamanDar.Application.UnitTests.Common;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Notifications.Queries.GetAll;

public class GetAllNotificationsQueryHandlerTests
{
    [Test]
    public async Task Handle_ExistingNotification_ReturnsMappedDto()
    {
        await using var context = TestApplicationDbContext.Create();
        context.Notifications.Add(new Notification
        {
            Id = 1,
            UserId = 2,
            Type = "task_assigned",
            Payload = "{}",
        });
        await context.SaveChangesAsync();
        var handler = new GetAllNotificationsQueryHandler(context);

        var result = await handler.Handle(new GetAllNotificationsQuery(), CancellationToken.None);

        result.ShouldHaveSingleItem();
        result[0].Id.ShouldBe(1);
        result[0].UserId.ShouldBe(2);
        result[0].Type.ShouldBe("task_assigned");
        result[0].Payload.ShouldBe("{}");
        result[0].IsRead.ShouldBeFalse();
    }

    [Test]
    public async Task Handle_NoNotifications_ReturnsEmptyList()
    {
        await using var context = TestApplicationDbContext.Create();
        var handler = new GetAllNotificationsQueryHandler(context);

        var result = await handler.Handle(new GetAllNotificationsQuery(), CancellationToken.None);

        result.ShouldBeEmpty();
    }
}
