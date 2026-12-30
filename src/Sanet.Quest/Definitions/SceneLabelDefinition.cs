using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Describes a localized text label positioned in scene-space content units.</summary>
/// <param name="Text">Localization key for the label text.</param>
/// <param name="Position">Top-left position of the label rectangle in scene space.</param>
/// <param name="Width">Label width in scene-space content units.</param>
/// <param name="Height">Label height in scene-space content units.</param>
public sealed record SceneLabelDefinition(
    TextKey Text,
    ScenePoint Position,
    double Width,
    double Height);
