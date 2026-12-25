namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual surface for the inline side-rail event feed.</summary>
public interface IMessageLogVisual
{
    /// <summary>Applies whether the event feed currently has visible entries.</summary>
    void SetVisible(bool visible);

    /// <summary>Applies the currently visible feed entries, ordered newest first.</summary>
    void SetEntries(IReadOnlyList<MessageVisualState> entries);

    /// <summary>Updates one visible feed entry in place without rebuilding the full feed.</summary>
    void UpdateEntry(MessageVisualState entry);
}
