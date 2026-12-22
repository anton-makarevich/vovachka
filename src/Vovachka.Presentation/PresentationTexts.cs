using Sanet.Quest;

namespace Sanet.Vovachka.Presentation;

/// <summary>Localization keys owned by presentation-level UI feedback.</summary>
public static class PresentationTexts
{
    /// <summary>Generic action failure fallback.</summary>
    public static readonly TextKey ActionFailed = new("ui.action.failed");

    /// <summary>Message shown when there is no save slot to continue from.</summary>
    public static readonly TextKey ContinueNoSave = new("ui.continue.no-save");

    /// <summary>Confirmation prompt for deleting a save slot.</summary>
    public static readonly TextKey DeleteConfirm = new("ui.delete.confirm");

    /// <summary>Status shown after a save slot is deleted.</summary>
    public static readonly TextKey DeleteCompleted = new("ui.delete.completed");

    /// <summary>Error shown when a save slot cannot be deleted.</summary>
    public static readonly TextKey DeleteFailed = new("ui.delete.failed");

    /// <summary>Error shown when a confirmed delete target no longer matches the stored save.</summary>
    public static readonly TextKey DeleteStale = new("ui.delete.stale");

    /// <summary>Status shown after a save is loaded.</summary>
    public static readonly TextKey LoadCompleted = new("ui.load.completed");

    /// <summary>Error shown when a save cannot be loaded.</summary>
    public static readonly TextKey LoadFailed = new("ui.load.failed");

    /// <summary>Error shown when the selected save slot does not exist.</summary>
    public static readonly TextKey LoadMissing = new("ui.load.missing");

    /// <summary>Status shown after an operation is cancelled.</summary>
    public static readonly TextKey OperationCancelled = new("ui.operation.cancelled");

    /// <summary>Status shown after the current game is saved.</summary>
    public static readonly TextKey SaveCompleted = new("ui.save.completed");

    /// <summary>Error shown when the current game cannot be saved.</summary>
    public static readonly TextKey SaveFailed = new("ui.save.failed");

    /// <summary>Placeholder shown when there are no save slots.</summary>
    public static readonly TextKey SavesEmpty = new("ui.saves.empty");

    /// <summary>Error shown when save slots cannot be listed.</summary>
    public static readonly TextKey SavesLoadFailed = new("ui.saves.load-failed");
}
