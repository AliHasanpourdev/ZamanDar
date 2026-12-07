using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.Features.Tags.Commands.Create;
using ZamanDar.Domain.Entities;
using Task = System.Threading.Tasks.Task;

namespace ZamanDar.Application.UnitTests.Features.Tags.Commands.Create;

public class CreateTagCommandHandlerTests
{
    private Mock<DbSet<Tag>> _tags = null!;
    private Mock<IApplicationDbContext> _context = null!;
    private CreateTagCommandHandler _handler = null!;

    [SetUp]
    public void Setup()
    {
        _tags = new Mock<DbSet<Tag>>();
        _context = new Mock<IApplicationDbContext>();
        _context.SetupGet(c => c.Tags).Returns(_tags.Object);
        _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handler = new CreateTagCommandHandler(_context.Object);
    }

    [Test]
    public async Task Handle_ValidCommand_AddsTrimmedTagAndSaves()
    {
        Tag? added = null;
        _tags.Setup(d => d.Add(It.IsAny<Tag>())).Callback<Tag>(tag => added = tag);

        await _handler.Handle(
            new CreateTagCommand { UserId = 1, Name = " work ", Color = "#FF0000" },
            CancellationToken.None);

        added.ShouldNotBeNull();
        added.UserId.ShouldBe(1);
        added.Name.ShouldBe("work");
        added.Color.ShouldBe("#FF0000");
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
