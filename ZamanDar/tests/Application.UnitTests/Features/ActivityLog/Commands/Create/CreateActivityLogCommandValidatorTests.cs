using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.ActivityLog.Commands.Create;

namespace ZamanDar.Application.UnitTests.Features.ActivityLog.Commands.Create;

public class CreateActivityLogCommandValidatorTests
{
    private readonly CreateActivityLogCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(ValidCommand());

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    [TestCase("TASK")]
    [TestCase(" Project ")]
    [TestCase("comment")]
    public void Validate_EntityTypeDifferentCaseOrPadding_IsValid(string entityType)
    {
        var result = _validator.Validate(ValidCommand() with { EntityType = entityType });

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    [TestCase("user")]
    [TestCase("0")]
    [TestCase("")]
    [TestCase("   ")]
    public void Validate_EntityTypeNotDefined_HasEntityTypeError(string entityType)
    {
        var result = _validator.Validate(ValidCommand() with { EntityType = entityType });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateActivityLogCommand.EntityType));
    }

    [Test]
    public void Validate_ActionNotDefined_HasActionError()
    {
        var result = _validator.Validate(ValidCommand() with { Action = "archive" });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateActivityLogCommand.Action));
    }

    [Test]
    public void Validate_UserIdNotPositive_HasUserIdError()
    {
        var result = _validator.Validate(ValidCommand() with { UserId = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateActivityLogCommand.UserId));
    }

    [Test]
    public void Validate_EntityIdNotPositive_HasEntityIdError()
    {
        var result = _validator.Validate(ValidCommand() with { EntityId = -1 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateActivityLogCommand.EntityId));
    }

    [Test]
    public void Validate_InvalidJsonMetadata_HasMetadataError()
    {
        var result = _validator.Validate(ValidCommand() with { Metadata = "{not json" });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateActivityLogCommand.Metadata));
    }

    [Test]
    public void Validate_NullMetadata_IsValid()
    {
        var result = _validator.Validate(ValidCommand() with { Metadata = null });

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_ValuesExceedMaxLength_HasErrorsForBothProperties()
    {
        var result = _validator.Validate(ValidCommand() with
        {
            EntityType = new string('a', 31),
            Action = new string('b', 51),
        });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateActivityLogCommand.EntityType));
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateActivityLogCommand.Action));
    }

    private static CreateActivityLogCommand ValidCommand() => new()
    {
        UserId = 1,
        EntityType = "task",
        EntityId = 42,
        Action = "create",
    };
}
