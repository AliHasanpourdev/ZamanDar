using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Tasks.Queries.GetAll;
using ZamanDar.Application.UnitTests.Common;
using TaskEntity = ZamanDar.Domain.Entities.Task;
using TaskStatus = ZamanDar.Domain.Enums.TaskStatus;

namespace ZamanDar.Application.UnitTests.Features.Tasks.Queries.GetAll;

public class GetAllTasksQueryHandlerTests
{
    [Test]
    public async Task Handle_ExistingTask_ReturnsMappedDto()
    {
        await using var context = TestApplicationDbContext.Create();
        context.Tasks.Add(new TaskEntity
        {
            Id = 1,
            ProjectId = 2,
            CreatorId = 3,
            Title = "Task",
            Status = TaskStatus.InProgress,
            Priority = 1,
        });
        await context.SaveChangesAsync();
        var handler = new GetAllTasksQueryHandler(context);

        var result = await handler.Handle(new GetAllTasksQuery(), CancellationToken.None);

        result.ShouldHaveSingleItem();
        result[0].Id.ShouldBe(1);
        result[0].ProjectId.ShouldBe(2);
        result[0].Title.ShouldBe("Task");
        result[0].Status.ShouldBe(TaskStatus.InProgress);
        result[0].Priority.ShouldBe((short)1);
    }

    [Test]
    public async Task Handle_NoTasks_ReturnsEmptyList()
    {
        await using var context = TestApplicationDbContext.Create();
        var handler = new GetAllTasksQueryHandler(context);

        var result = await handler.Handle(new GetAllTasksQuery(), CancellationToken.None);

        result.ShouldBeEmpty();
    }
}
