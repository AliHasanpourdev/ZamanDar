using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.ProjectMembers.Commands.Create;
using ZamanDar.Domain.Enums;

namespace ZamanDar.Application.UnitTests.Features.ProjectMembers.Commands.Create;

public class CreateProjectMemberCommandValidatorTests
{
    private readonly CreateProjectMemberCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(ValidCommand());

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_ProjectIdNotPositive_HasProjectIdError()
    {
        var result = _validator.Validate(ValidCommand() with { ProjectId = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateProjectMemberCommand.ProjectId));
    }

    [Test]
    public void Validate_UserIdNotPositive_HasUserIdError()
    {
        var result = _validator.Validate(ValidCommand() with { UserId = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateProjectMemberCommand.UserId));
    }

    [Test]
    public void Validate_RoleOutOfRange_HasRoleError()
    {
        var result = _validator.Validate(ValidCommand() with { Role = (ProjectRole)99 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateProjectMemberCommand.Role));
    }

    private static CreateProjectMemberCommand ValidCommand() => new()
    {
        ProjectId = 1,
        UserId = 2,
    };
}
