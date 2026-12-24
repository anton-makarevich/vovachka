using Gum.Forms.Controls;
using Gum.Wireframe;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>
/// Root panel for modal game overlays. Renderers draw <see cref="OverlayPanelStyle.Default"/>
/// as an opaque background and border behind the panel's child controls.
/// </summary>
public sealed class OverlayPanel : Panel
{
    /// <summary>Attaches a background element behind the panel's child controls.</summary>
    /// <param name="background">Gum element to attach as the panel's backmost child.</param>
    public void AttachBackground(GraphicalUiElement background)
    {
        ArgumentNullException.ThrowIfNull(background);
        if (!ReferenceEquals(background.Parent, Visual))
        {
            AddChild(background);
        }

        var children = Visual.Children;
        var index = children.IndexOf(background);
        if (index > 0)
        {
            children.Move(index, 0);
        }
    }
}
