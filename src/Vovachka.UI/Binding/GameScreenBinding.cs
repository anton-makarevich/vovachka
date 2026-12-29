using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Owns all game-screen binders and their visual-target subscriptions.</summary>
public sealed class GameScreenBinding : IDisposable
{
    private readonly GameViewModel _viewModel;
    private bool _isAttached;

    /// <summary>Creates the binders for all game-screen components.</summary>
    public GameScreenBinding(
        GameViewModel viewModel,
        ISceneVisual sceneVisual,
        IToolbarVisual toolbarVisual,
        IInventoryVisual inventoryVisual,
        IMessageLogVisual messageLogVisual,
        IDialogueVisual dialogueVisual,
        IGameOverVisual gameOverVisual,
        ISaveLoadVisual saveLoadVisual,
        IMenuVisual menuVisual,
        ISettingsVisual? settingsVisual = null)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        _viewModel = viewModel;
        Scene = new SceneBinder(viewModel, new SceneUiCommands(viewModel.Scene), sceneVisual);
        Toolbar = new ToolbarBinder(viewModel, toolbarVisual);
        Inventory = new InventoryBinder(viewModel, new InventoryUiCommands(viewModel.Inventory), inventoryVisual);
        MessageLog = new MessageLogBinder(viewModel.MessageLog, messageLogVisual);
        Dialogue = new DialogueBinder(viewModel.Dialogue, dialogueVisual);
        GameOver = new GameOverBinder(viewModel.GameOver, gameOverVisual);
        SaveLoad = new SaveLoadBinder(viewModel.SaveLoad, saveLoadVisual);
        Menu = new MenuBinder(viewModel, menuVisual);
        Settings = new SettingsBinder(viewModel.Settings, settingsVisual ?? new NullSettingsVisual());
    }

    /// <summary>Scene binder and input adapter.</summary>
    public SceneBinder Scene { get; }

    /// <summary>Toolbar binder and input adapter.</summary>
    public ToolbarBinder Toolbar { get; }

    /// <summary>Inventory overlay binder and input adapter.</summary>
    public InventoryBinder Inventory { get; }

    /// <summary>Inline side-rail event feed binder.</summary>
    public MessageLogBinder MessageLog { get; }

    /// <summary>Dialogue overlay binder and input adapter.</summary>
    public DialogueBinder Dialogue { get; }

    /// <summary>Game Over overlay binder and input adapter.</summary>
    public GameOverBinder GameOver { get; }

    /// <summary>Save/load overlay binder and input adapter.</summary>
    public SaveLoadBinder SaveLoad { get; }

    /// <summary>Pause menu overlay binder and input adapter.</summary>
    public MenuBinder Menu { get; }

    /// <summary>Shared settings overlay binder and input adapter.</summary>
    public SettingsBinder Settings { get; }

    /// <summary>Whether the screen binding is attached.</summary>
    public bool IsAttached => _isAttached;

    /// <summary>Snapshot of blocking overlay visibility and gameplay input state.</summary>
    public GameOverlayState OverlayState => new(
        _viewModel.Inventory.IsOpen,
        _viewModel.Dialogue.IsActive,
        _viewModel.GameOver.IsOpen,
        _viewModel.SaveLoad.IsOpen,
        _viewModel.IsMenuOpen,
        _viewModel.CanAcceptGameplayInput,
        _viewModel.IsSettingsOpen);

    /// <summary>Whether the game session currently accepts gameplay input.</summary>
    public bool CanAcceptGameplayInput => _viewModel.CanAcceptGameplayInput;

    /// <summary>Attaches all child binders.</summary>
    public void Attach()
    {
        if (_isAttached)
        {
            return;
        }

        _isAttached = true;
        Scene.Attach();
        Toolbar.Attach();
        Inventory.Attach();
        MessageLog.Attach();
        Dialogue.Attach();
        GameOver.Attach();
        SaveLoad.Attach();
        Menu.Attach();
        Settings.Attach();
    }

    /// <summary>Detaches all child binders.</summary>
    public void Detach()
    {
        if (!_isAttached)
        {
            return;
        }

        _isAttached = false;
        Settings.Detach();
        Menu.Detach();
        SaveLoad.Detach();
        GameOver.Detach();
        Dialogue.Detach();
        MessageLog.Detach();
        Inventory.Detach();
        Toolbar.Detach();
        Scene.Detach();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Detach();
        Scene.Dispose();
        Toolbar.Dispose();
        Inventory.Dispose();
        MessageLog.Dispose();
        Dialogue.Dispose();
        GameOver.Dispose();
        SaveLoad.Dispose();
        Menu.Dispose();
        Settings.Dispose();
        GC.SuppressFinalize(this);
    }
}
