namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual state of one save slot row.</summary>
public sealed record SaveSlotVisualState(
    string SlotId,
    string Title,
    string ChapterName,
    string SceneName,
    string SavedAtDisplay);
