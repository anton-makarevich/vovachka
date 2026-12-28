using Sanet.Quest.Core;
using Sanet.Quest.Rules.Conditions;

namespace Sanet.Quest.Validation;

/// <summary>Detects statically contradictory condition sets used by connection guards.</summary>
internal static class ConditionSatisfiability
{
    internal static bool IsUnsatisfiable(IReadOnlyList<IQuestCondition>? conditions)
    {
        if (conditions is null || conditions.Count == 0)
        {
            return false;
        }

        var constraints = new ConstraintSet();
        foreach (var condition in conditions)
        {
            if (Apply(condition, constraints))
            {
                return true;
            }
        }

        return constraints.IsUnsatisfiable;
    }

    private static bool Apply(IQuestCondition condition, ConstraintSet constraints)
    {
        if (ApplyVariable(condition, constraints))
        {
            return constraints.IsUnsatisfiable;
        }

        switch (condition)
        {
            case FlagSet flagSet:
                constraints.SetFlag(flagSet.Flag);
                break;
            case FlagClear flagClear:
                constraints.ClearFlag(flagClear.Flag);
                break;
            case SceneIs sceneIs:
                if (constraints.Scene is not null && constraints.Scene != sceneIs.Scene)
                {
                    constraints.IsUnsatisfiable = true;
                }

                constraints.Scene = sceneIs.Scene;
                break;
            case ChapterIs chapterIs:
                if (constraints.Chapter is not null && constraints.Chapter != chapterIs.Chapter)
                {
                    constraints.IsUnsatisfiable = true;
                }

                constraints.Chapter = chapterIs.Chapter;
                break;
            case AllOf allOf:
                return ApplyAll(allOf.Conditions, constraints);
            case AnyOf anyOf:
                return ApplyAny(anyOf.Conditions, constraints);
            case NotCondition not:
                return ApplyNot(not.Condition, constraints);
        }

        return constraints.IsUnsatisfiable;
    }

    private static bool ApplyVariable(IQuestCondition condition, ConstraintSet constraints)
    {
        switch (condition)
        {
            case VariableEquals equals:
                constraints.Tighten(new VariableReference(equals.Variable), equals.Value, equals.Value);
                break;
            case VariableAtLeast atLeast:
                constraints.Tighten(new VariableReference(atLeast.Variable), atLeast.Value, int.MaxValue);
                break;
            case VariableAtMost atMost:
                constraints.Tighten(new VariableReference(atMost.Variable), int.MinValue, atMost.Value);
                break;
            case ItemVariableEquals equals:
                constraints.Tighten(new VariableReference(equals.Variable, equals.Item), equals.Value, equals.Value);
                break;
            case ItemVariableAtLeast atLeast:
                constraints.Tighten(new VariableReference(atLeast.Variable, atLeast.Item), atLeast.Value, int.MaxValue);
                break;
            case ItemVariableAtMost atMost:
                constraints.Tighten(new VariableReference(atMost.Variable, atMost.Item), int.MinValue, atMost.Value);
                break;
            default:
                return false;
        }

        return true;
    }

    private static bool ApplyAll(IReadOnlyList<IQuestCondition>? conditions, ConstraintSet constraints)
    {
        if (conditions is null)
        {
            return false;
        }

        foreach (var condition in conditions)
        {
            if (Apply(condition, constraints))
            {
                return true;
            }
        }

        return constraints.IsUnsatisfiable;
    }

    private static bool ApplyAny(IReadOnlyList<IQuestCondition>? conditions, ConstraintSet constraints)
    {
        if (conditions is null || conditions.Count == 0)
        {
            return true;
        }

        foreach (var condition in conditions)
        {
            var branch = constraints.Clone();
            if (!Apply(condition, branch) && !branch.IsUnsatisfiable)
            {
                return false;
            }
        }

        return true;
    }

    private static bool ApplyNot(IQuestCondition condition, ConstraintSet constraints)
    {
        switch (condition)
        {
            case FlagSet flagSet:
                constraints.ClearFlag(flagSet.Flag);
                break;
            case FlagClear flagClear:
                constraints.SetFlag(flagClear.Flag);
                break;
            case NotCondition nested:
                return Apply(nested.Condition, constraints);
            default:
                return constraints.IsUnsatisfiable;
        }

        return constraints.IsUnsatisfiable;
    }

    private sealed class ConstraintSet
    {
        private readonly Dictionary<VariableReference, (int Min, int Max)> _variables = [];

        public HashSet<FlagId> SetFlags { get; } = [];

        public HashSet<FlagId> ClearFlags { get; } = [];

        public SceneId? Scene { get; set; }

        public ChapterId? Chapter { get; set; }

        public bool IsUnsatisfiable { get; set; }

        public void SetFlag(FlagId flag)
        {
            SetFlags.Add(flag);
            if (ClearFlags.Contains(flag))
            {
                IsUnsatisfiable = true;
            }
        }

        public void ClearFlag(FlagId flag)
        {
            ClearFlags.Add(flag);
            if (SetFlags.Contains(flag))
            {
                IsUnsatisfiable = true;
            }
        }

        public void Tighten(VariableReference variable, int min, int max)
        {
            var current = _variables.TryGetValue(variable, out var existing)
                ? existing
                : (Min: int.MinValue, Max: int.MaxValue);
            var next = (Min: Math.Max(current.Min, min), Max: Math.Min(current.Max, max));
            _variables[variable] = next;
            if (next.Min > next.Max)
            {
                IsUnsatisfiable = true;
            }
        }

        public ConstraintSet Clone()
        {
            var clone = new ConstraintSet
            {
                Scene = Scene,
                Chapter = Chapter,
                IsUnsatisfiable = IsUnsatisfiable
            };
            foreach (var flag in SetFlags)
            {
                clone.SetFlags.Add(flag);
            }

            foreach (var flag in ClearFlags)
            {
                clone.ClearFlags.Add(flag);
            }

            foreach (var variable in _variables)
            {
                clone._variables[variable.Key] = variable.Value;
            }

            return clone;
        }
    }
}
