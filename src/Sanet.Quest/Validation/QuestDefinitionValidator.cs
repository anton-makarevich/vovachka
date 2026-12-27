using Sanet.Quest.Definitions;

namespace Sanet.Quest.Validation;

/// <summary>Validates a quest definition before it is run.</summary>
public sealed class QuestDefinitionValidator
{
    private readonly QuestDefinition _definition;

    /// <summary>Creates a validator for a quest definition.</summary>
    public QuestDefinitionValidator(QuestDefinition definition)
    {
        _definition = definition ?? throw new ArgumentNullException(nameof(definition));
    }

    /// <summary>Validates the definition and returns all discovered errors.</summary>
    public QuestValidationResult Validate()
    {
        var errors = new List<QuestValidationError>();
        WorldPartValidator.Validate(_definition, errors);
        SceneDefinitionValidator.Validate(_definition, errors);
        DialogueDefinitionValidator.Validate(_definition, errors);
        SequenceDefinitionValidator.Validate(_definition, errors);
        QuestRuleValidator.Validate(_definition, errors);
        SceneGraphValidator.Validate(_definition, errors);
        return new QuestValidationResult(errors);
    }
}
