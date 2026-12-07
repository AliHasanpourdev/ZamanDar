using NUnit.Framework;
using Shouldly;
using ZamanDar.Application.Features.ProjectMembers.Commands.Delete;

namespace ZamanDar.Application.UnitTests.Features.ProjectMembers.Commands.Delete;

public class DeleteProjectMemberCommandValidatorTests
{
    private readonly DeleteProjectMemberCommandValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_IsValid()
    {
        var result = _validator.Validate(new DeleteProjectMemberCommand { ProjectId = 1, UserId = 2 });

        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Validate_ProjectIdNotPositive_HasProjectIdError()
    {
        var result = _validator.Validate(new DeleteProjectMemberCommand { ProjectId = 0, UserId = 2 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(DeleteProjectMemberCommand.ProjectId));
    }

    [Test]
    public void Validate_UserIdNotPositive_HasUserIdError()
    {
        var result = _validator.Validate(new DeleteProjectMemberCommand { ProjectId = 1, UserId = 0 });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(DeleteProjectMemberCommand.UserId));
    }
}
