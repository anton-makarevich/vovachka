using Gum.Forms.Controls;

namespace Sanet.Vovachka.UI.Components;

/// <summary>
/// Root panel for one event feed entry. Renderers draw its highlight/background
/// from <see cref="Styles.EventFeedEntryStyle"/> based on <see cref="IsNewest"/> and <see cref="Opacity"/>.
/// </summary>
public sealed class EventFeedEntryPanel : Panel
{
    /// <summary>Whether this entry is currently the newest highlighted feed entry.</summary>
    public bool IsNewest { get; set; }

    /// <summary>Current fade opacity in the range 0 to 1.</summary>
    public float Opacity { get; set; } = 1f;
}
