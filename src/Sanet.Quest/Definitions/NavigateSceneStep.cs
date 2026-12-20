namespace Sanet.Quest;

/// <summary>Navigates through a declared scene connection.</summary>
public sealed record NavigateSceneStep(SceneConnectionId Connection) : SequenceStep;
