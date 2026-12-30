using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Reports that an animated scene sprite changed its scene-space top-left position.</summary>
public sealed record SceneSpriteMovedEvent(string AssetKey, ScenePoint Position) : QuestEvent;
