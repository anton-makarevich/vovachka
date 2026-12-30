using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Animates a scene sprite linearly between two scene-space top-left positions.</summary>
/// <param name="AssetKey">Sprite asset key from the owning scene definition.</param>
/// <param name="From">Starting top-left sprite position.</param>
/// <param name="To">Ending top-left sprite position.</param>
/// <param name="Duration">Time the movement takes.</param>
public sealed record MoveSceneSpriteStep(
    string AssetKey,
    ScenePoint From,
    ScenePoint To,
    TimeSpan Duration) : SequenceStep;
