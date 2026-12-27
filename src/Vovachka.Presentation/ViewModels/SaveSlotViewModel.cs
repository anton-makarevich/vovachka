using System.Globalization;
using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest.Core;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Presentation projection of one save slot's metadata.</summary>
public sealed class SaveSlotViewModel : BindableBase
{
    private string _title;
    private string _chapterName;
    private string _sceneName;

    /// <summary>Creates a save slot view model with localized metadata.</summary>
    public SaveSlotViewModel(SaveSlotInfo info, ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(info);
        ArgumentNullException.ThrowIfNull(localization);
        Info = info;
        _title = LocalizationHelper.Resolve(localization, info.TitleKey);
        _chapterName = LocalizationHelper.Resolve(localization, info.ChapterNameKey);
        _sceneName = LocalizationHelper.Resolve(localization, info.SceneNameKey);
    }

    /// <summary>Underlying presentation-neutral slot metadata.</summary>
    public SaveSlotInfo Info { get; }

    /// <summary>Slot identifier passed to the save store.</summary>
    public string SlotId => Info.SlotId;

    /// <summary>Localization key for the display title.</summary>
    public TextKey TitleKey => Info.TitleKey;

    /// <summary>Localization key for the chapter name.</summary>
    public TextKey ChapterNameKey => Info.ChapterNameKey;

    /// <summary>Localization key for the scene name.</summary>
    public TextKey SceneNameKey => Info.SceneNameKey;

    /// <summary>Localized save title.</summary>
    public string Title
    {
        get => _title;
        private set => SetProperty(ref _title, value);
    }

    /// <summary>Localized chapter name.</summary>
    public string ChapterName
    {
        get => _chapterName;
        private set => SetProperty(ref _chapterName, value);
    }

    /// <summary>Localized scene name.</summary>
    public string SceneName
    {
        get => _sceneName;
        private set => SetProperty(ref _sceneName, value);
    }

    /// <summary>UTC timestamp stored in the snapshot.</summary>
    public DateTimeOffset SavedAtUtc => Info.SavedAtUtc;

    /// <summary>Culture-invariant display timestamp for the snapshot timestamp.</summary>
    public string SavedAtDisplay => SavedAtUtc.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    /// <summary>Wall-clock time stamped when this slot revision was written.</summary>
    public DateTimeOffset WrittenAtUtc => Info.WrittenAtUtc;

    /// <summary>Culture-invariant display timestamp for the write timestamp.</summary>
    public string WrittenAtDisplay => WrittenAtUtc.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    /// <summary>Unique identity token for this slot revision.</summary>
    public string SaveId => Info.SaveId;

    internal int MutationVersion { get; set; }

    internal SaveSlotViewModel(string slotId)
    {
        Info = new SaveSlotInfo(slotId, default, default, default, default, default, default);
        _title = string.Empty;
        _chapterName = string.Empty;
        _sceneName = string.Empty;
    }

    /// <summary>Whether this slot matches the current world content version.</summary>
    public bool IsCompatible => Info.IsCompatible;

    /// <summary>Chapter the save belongs to.</summary>
    public ChapterId Chapter => Info.Chapter;

    /// <summary>Scene the save belongs to.</summary>
    public SceneId Scene => Info.Scene;

    /// <summary>Ending recorded in the save, when present.</summary>
    public EndingId? Ending => Info.Ending;

    internal void RefreshLocalization(ILocalizationService localization)
    {
        Title = LocalizationHelper.Resolve(localization, TitleKey);
        ChapterName = LocalizationHelper.Resolve(localization, ChapterNameKey);
        SceneName = LocalizationHelper.Resolve(localization, SceneNameKey);
    }
}
