using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>
/// Root panel for one event feed entry. Owns its background and updates it from
/// <see cref="EventFeedEntryStyle"/> based on <see cref="IsNewest"/> and <see cref="Opacity"/>.
/// </summary>
public sealed class EventFeedEntryPanel : Panel
{
    private readonly EventFeedEntryBackground _background;
    private bool _isNewest;
    private float _opacity = 1f;

    /// <summary>Creates an event feed entry panel with its background behind child controls.</summary>
    public EventFeedEntryPanel()
    {
        _background = new EventFeedEntryBackground();
        AddChild(_background);
        ApplyBackground();
    }

    /// <summary>Whether this entry is currently the newest highlighted feed entry.</summary>
    public bool IsNewest
    {
        get => _isNewest;
        set
        {
            if (_isNewest == value)
            {
                return;
            }

            _isNewest = value;
            ApplyBackground();
        }
    }

    /// <summary>Current fade opacity in the range 0 to 1.</summary>
    public float Opacity
    {
        get => _opacity;
        set
        {
            if (_opacity == value)
            {
                return;
            }

            _opacity = value;
            ApplyBackground();
        }
    }

    private void ApplyBackground() =>
        _background.Apply(EventFeedEntryStyle.For(_isNewest), _opacity);
}
