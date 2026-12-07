using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.ProjectMembers.Commands.Update;
using ZamanDar.Domain.Enums;

namespace ZamanDar.Application.UnitTests.Features.ProjectMembers.Commands.Update;

public class UpdateProjectMemberCommandValidatorTests
{
    private readonly UpdateProjectMemberCommandValidator _validator = new();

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
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateProjectMemberCommand.ProjectId));
    }

    [Test]
    public void Validate_RoleOutOfRange_HasRoleError()
    {
        var result = _validator.Validate(ValidCommand() with { Role = (ProjectRole)99 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(UpdateProjectMemberCommand.Role));
    }

    private static UpdateProjectMemberCommand ValidCommand() => new()
    {
        ProjectId = 1,
        UserId = 2,
        Role = ProjectRole.Editor,
    };
}
