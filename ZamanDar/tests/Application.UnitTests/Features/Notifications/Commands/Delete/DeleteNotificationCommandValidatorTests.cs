using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.Notifications.Commands.Delete;

namespace ZamanDar.Application.UnitTests.Features.Notifications.Commands.Delete;

public class DeleteNotificationCommandValidatorTests
{
    private readonly DeleteNotificationCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(new DeleteNotificationCommand { Id = 1 });

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_IdNotPositive_HasIdError()
    {
        var result = _validator.Validate(new DeleteNotificationCommand { Id = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(DeleteNotificationCommand.Id));
    }
}
