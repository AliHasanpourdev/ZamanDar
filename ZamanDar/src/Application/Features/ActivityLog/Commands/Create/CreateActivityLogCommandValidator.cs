using System.Text.Json;
using ZamanDar.Domain.Enums;

namespace ZamanDar.Application.Features.ActivityLog.Commands.Create;

public sealed class CreateActivityLogCommandValidator : AbstractValidator<CreateActivityLogCommand>
{
    private static readonly string[] AllowedEntityTypes = Enum.GetNames<ActivityEntityType>();
    private static readonly string[] AllowedActions = Enum.GetNames<ActivityAction>();

    public CreateActivityLogCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("'{PropertyName}' must be greater than 0.");

        RuleFor(x => x.EntityType)
            .NotEmpty()
            .MaximumLength(30)
            .Must(BeDefinedEntityType)
            .WithMessage($"'{{PropertyName}}' must be one of: {FormatValues(AllowedEntityTypes)}.");

        RuleFor(x => x.EntityId)
            .GreaterThan(0)
            .WithMessage("'{PropertyName}' must be greater than 0.");

        RuleFor(x => x.Action)
            .NotEmpty()
            .MaximumLength(50)
            .Must(BeDefinedAction)
            .WithMessage($"'{{PropertyName}}' must be one of: {FormatValues(AllowedActions)}.");

        RuleFor(x => x.Metadata)
            .Must(BeValidJson)
            .When(x => !string.IsNullOrWhiteSpace(x.Metadata))
            .WithMessage("'{PropertyName}' must be a valid JSON document.");
    }

    private static bool BeDefinedEntityType(string? entityType)
        => entityType is not null
           && AllowedEntityTypes.Contains(entityType.Trim(), StringComparer.OrdinalIgnoreCase);

    private static bool BeDefinedAction(string? action)
        => action is not null
           && AllowedActions.Contains(action.Trim(), StringComparer.OrdinalIgnoreCase);

    private static string FormatValues(IEnumerable<string> values)
        => string.Join(", ", values.Select(value => value.ToLowerInvariant()));

    private static bool BeValidJson(string? metadata)
    {
        if (string.IsNullOrWhiteSpace(metadata))
        {
            return true;
        }

        try
        {
            using var document = JsonDocument.Parse(metadata);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
