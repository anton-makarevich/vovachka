namespace Sanet.Quest.Rules;

/// <summary>Specificity levels from most specific target rule to world default.</summary>
internal enum RuleSpecificity
{
    TargetTool = 1,
    TargetVerb = 2,
    TargetDefault = 3,
    SceneTool = 4,
    SceneVerb = 5,
    SceneDefault = 6,
    WorldDefault = 7
}
