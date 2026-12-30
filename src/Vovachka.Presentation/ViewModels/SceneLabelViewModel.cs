using Sanet.Quest.Definitions;
using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Presentation projection of one localized scene text label.</summary>
public sealed class SceneLabelViewModel
{
    /// <summary>Creates a label view model from its definition and resolved text.</summary>
    public SceneLabelViewModel(SceneLabelDefinition definition, string text)
    {
        ArgumentNullException.ThrowIfNull(definition);
        TextKey = definition.Text;
        Text = text;
        Position = new SceneCoordinate(definition.Position.X, definition.Position.Y);
        Width = definition.Width;
        Height = definition.Height;
    }

    /// <summary>Localization key for the label text.</summary>
    public TextKey TextKey { get; }

    /// <summary>Resolved localized label text.</summary>
    public string Text { get; }

    /// <summary>Top-left label position in scene-space content units.</summary>
    public SceneCoordinate Position { get; }

    /// <summary>Label width in scene-space content units.</summary>
    public double Width { get; }

    /// <summary>Label height in scene-space content units.</summary>
    public double Height { get; }
}
