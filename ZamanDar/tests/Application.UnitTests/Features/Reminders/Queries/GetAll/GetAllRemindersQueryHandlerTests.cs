using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Reminders.Queries.GetAll;
using ZamanDar.Application.UnitTests.Common;
using ZamanDar.Domain.Entities;
using ZamanDar.Domain.Enums;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Reminders.Queries.GetAll;

public class GetAllRemindersQueryHandlerTests
{
    [Test]
    public async Task Handle_ExistingReminder_ReturnsMappedDto()
    {
        await using var context = TestApplicationDbContext.Create();
        var remindAt = DateTimeOffset.UtcNow.AddHours(1);
        context.Reminders.Add(new Reminder
        {
            Id = 1,
            TaskId = 2,
            RemindAt = remindAt,
            Channel = ReminderChannel.Email,
        });
        await context.SaveChangesAsync();
        var handler = new GetAllRemindersQueryHandler(context);

        var result = await handler.Handle(new GetAllRemindersQuery(), CancellationToken.None);

        result.ShouldHaveSingleItem();
        result[0].Id.ShouldBe(1);
        result[0].TaskId.ShouldBe(2);
        result[0].RemindAt.ShouldBe(remindAt);
        result[0].Channel.ShouldBe(ReminderChannel.Email);
        result[0].IsSent.ShouldBeFalse();
    }

    [Test]
    public async Task Handle_NoReminders_ReturnsEmptyList()
    {
        await using var context = TestApplicationDbContext.Create();
        var handler = new GetAllRemindersQueryHandler(context);

        var result = await handler.Handle(new GetAllRemindersQuery(), CancellationToken.None);

        result.ShouldBeEmpty();
    }
}
