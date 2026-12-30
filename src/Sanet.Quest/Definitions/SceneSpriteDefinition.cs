using Sanet.Quest.Core;
using Sanet.Quest.Rules.Conditions;

namespace Sanet.Quest.Definitions;

/// <summary>Describes a visual sprite or overlay positioned in scene-space content units.</summary>
/// <param name="AssetKey">Renderer-neutral asset key for the sprite image.</param>
/// <param name="Position">Top-left position of the sprite in scene space.</param>
/// <param name="Width">Sprite width in scene-space content units.</param>
/// <param name="Height">Sprite height in scene-space content units.</param>
/// <param name="VisibleWhen">Optional conditions that control whether the sprite is drawn.</param>
/// <param name="LinkedHotspot">
/// Optional hotspot whose evaluated visibility also controls whether the sprite is drawn.
/// </param>
public sealed record SceneSpriteDefinition(
    string AssetKey,
    ScenePoint Position,
    double Width,
    double Height,
    IReadOnlyList<IQuestCondition>? VisibleWhen = null,
    HotspotId? LinkedHotspot = null,
    bool AboveActors = false);
