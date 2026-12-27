using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Navigates through a declared scene connection.</summary>
public sealed record NavigateSceneStep(SceneConnectionId Connection) : SequenceStep;
