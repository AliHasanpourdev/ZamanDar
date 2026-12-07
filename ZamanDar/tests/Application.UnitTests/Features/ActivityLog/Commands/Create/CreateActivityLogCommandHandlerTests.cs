using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.ActivityLog.Commands.Create;
using ActivityLogEntity = ZamanDar.Domain.Entities.ActivityLog;

namespace ZamanDar.Application.UnitTests.Features.ActivityLog.Commands.Create;

public class CreateActivityLogCommandHandlerTests
{
    private Mock<DbSet<ActivityLogEntity>> _activityLogs = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private CreateActivityLogCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _activityLogs = new Mock<DbSet<ActivityLogEntity>>();
        _context = new Mock<IApplicationDbContext>();

        _context.SetupGet(c => c.ActivityLogs).Returns(_activityLogs.Object);
        _context
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new CreateActivityLogCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_CaseAndPadding_StoresCanonicalValues()
    {
        ActivityLogEntity? added = null;
        _activityLogs
            .Setup(d => d.Add(It.IsAny<ActivityLogEntity>()))
            .Callback<ActivityLogEntity>(entity => added = entity);

        await _handler.Handle(Command(" TASK ", " Create "), CancellationToken.None);

        added.ShouldNotBeNull();
        added.EntityType.ShouldBe("task");
        added.Action.ShouldBe("create");
    }

    [Test]
    public async Task Handle_ValidCommand_SavesOnceWithCreatedAt()
    {
        ActivityLogEntity? added = null;
        _activityLogs
            .Setup(d => d.Add(It.IsAny<ActivityLogEntity>()))
            .Callback<ActivityLogEntity>(entity => added = entity);

        var before = DateTimeOffset.UtcNow;
        await _handler.Handle(Command("task", "create"), CancellationToken.None);

        added.ShouldNotBeNull();
        added.CreatedAt.ShouldBeGreaterThanOrEqualTo(before);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static CreateActivityLogCommand Command(string entityType, string action) => new()
    {
        UserId = 1,
        EntityType = entityType,
        EntityId = 42,
        Action = action,
    };
}
