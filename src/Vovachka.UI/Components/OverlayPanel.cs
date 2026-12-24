using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>
/// Root panel for modal game overlays. Creates an opaque palette background and border behind
/// its child controls when constructed.
/// </summary>
public sealed class OverlayPanel : Panel
{
    /// <summary>Creates a modal overlay root with its default panel background.</summary>
    public OverlayPanel()
    {
        AddChild(new OverlayPanelBackground(OverlayPanelStyle.Default));
    }
}
