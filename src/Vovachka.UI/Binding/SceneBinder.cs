using System.ComponentModel;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Binds <see cref="SceneViewModel"/> and toolbar feedback to an <see cref="ISceneVisual"/>.</summary>
public sealed class SceneBinder : IDisposable
{
    private readonly GameViewModel _game;
    private readonly SceneUiCommands _commands;
    private readonly ISceneVisual _visual;
    private readonly BindingScope _scope = new();
    private bool _isAttached;
    private string? _hoverCursorKey;
    private bool _pointerOutsideScene;
    private ScenePointer? _lastPointer;

    /// <summary>Creates a scene binder for the supplied game view model, command facade and visual target.</summary>
    public SceneBinder(GameViewModel game, SceneUiCommands commands, ISceneVisual visual)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(commands);
        ArgumentNullException.ThrowIfNull(visual);
        _game = game;
        _commands = commands;
        _visual = visual;
    }

    /// <summary>Whether this binder is attached to the view model and visual target.</summary>
    public bool IsAttached => _isAttached;

    /// <summary>Subscribes to view-model and visual input events and applies the current state.</summary>
    public void Attach()
    {
        if (_isAttached)
        {
            return;
        }

        _isAttached = true;
        _scope.AddPropertyChanged(_game, OnGamePropertyChanged);
        _scope.AddPropertyChanged(_game.Scene, OnScenePropertyChanged);
        _scope.AddPropertyChanged(_game.Toolbar, OnToolbarPropertyChanged);
        _scope.AddPropertyChanged(_game.Inventory, OnInventoryPropertyChanged);
        _visual.SceneClicked += OnSceneClicked;
        _visual.ScenePointerMoved += OnScenePointerMoved;
        ApplyAll();
    }

    /// <summary>Unsubscribes all view-model and visual input events.</summary>
    public void Detach()
    {
        if (!_isAttached)
        {
            return;
        }

        _isAttached = false;
        _visual.SceneClicked -= OnSceneClicked;
        _visual.ScenePointerMoved -= OnScenePointerMoved;
        _scope.Clear();
    }

    /// <summary>Sends a hotspot click through the scene command facade.</summary>
    public void ClickHotspot(string hotspotId) => _commands.ClickHotspotByIdCommand.Execute(hotspotId);

    /// <summary>Sends a scene-space click through the scene command facade.</summary>
    public void ClickScene(SceneCoordinate point) => _commands.ClickSceneCoordinateCommand.Execute(point);

    /// <summary>Sends a scene-space walk request through the scene command facade.</summary>
    public void WalkTo(SceneCoordinate point) => _commands.WalkToCoordinateCommand.Execute(point);

    /// <summary>Maps viewport pointer coordinates to scene space and issues a scene click.</summary>
    public void ClickViewport(double viewX, double viewY, double viewWidth, double viewHeight)
    {
        var point = SceneCoordinateMapper.MapToScene(
            viewX,
            viewY,
            viewWidth,
            viewHeight,
            _game.Scene.SceneWidth,
            _game.Scene.SceneHeight);
        ClickScene(point);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Detach();
        GC.SuppressFinalize(this);
    }

    private void ApplyAll()
    {
        ApplyHeader();
        _visual.SetSceneExtent(_game.Scene.SceneWidth, _game.Scene.SceneHeight);
        ApplyHotspots();
        ApplySprites();
        ApplyLabels();
        ApplyActors();
        ApplyHero();
        ApplyCursor();
        ApplyInputEnabled();
    }

    private void ApplyHeader() =>
        _visual.SetSceneHeader(
            _game.Scene.CurrentSceneKey,
            _game.Scene.SceneName,
            _game.Scene.BackgroundKey);

    private void ApplyHotspots()
    {
        var hotspots = new List<HotspotVisualState>(_game.Scene.Hotspots.Count);
        foreach (var hotspot in _game.Scene.Hotspots)
        {
            hotspots.Add(new HotspotVisualState(
                hotspot.IdValue,
                hotspot.Name,
                hotspot.IsVisible,
                hotspot.IsEnabled,
                hotspot.IsClickable,
                hotspot.Priority,
                hotspot.ShapePoints));
        }

        _visual.SetHotspots(hotspots);
    }

    private void ApplyActors()
    {
        var actors = new List<SceneActorVisualState>(_game.Scene.Actors.Count);
        foreach (var actor in _game.Scene.Actors)
        {
            actors.Add(new SceneActorVisualState(
                actor.IdValue,
                actor.Position,
                actor.AnimationKey,
                actor.FrameKeys,
                actor.FrameWidth,
                actor.FrameHeight,
                actor.FootAnchorRatio,
                actor.IsMoving));
        }

        _visual.SetActors(actors);
    }

    private void ApplyHero()
    {
        var scene = _game.Scene;
        _visual.SetHero(new HeroVisualState(
            new SceneCoordinate(scene.HeroX, scene.HeroY),
            scene.HeroFacingKey,
            scene.HeroAnimationKey,
            scene.HeroFrameKeys,
            scene.HeroVisible,
            scene.HeroIsMoving));
    }

    private void ApplySprites()
    {
        var sprites = new List<SceneSpriteVisualState>(_game.Scene.Sprites.Count);
        foreach (var sprite in _game.Scene.Sprites)
        {
            sprites.Add(new SceneSpriteVisualState(
                sprite.AssetKey,
                sprite.Position,
                sprite.Width,
                sprite.Height,
                sprite.AboveActors,
                sprite.FrameKeys,
                sprite.FrameDuration));
        }

        _visual.SetSceneSprites(sprites);
    }

    private void ApplyLabels()
    {
        var labels = new List<SceneLabelVisualState>(_game.Scene.Labels.Count);
        foreach (var label in _game.Scene.Labels)
        {
            labels.Add(new SceneLabelVisualState(
                label.Text,
                label.Position,
                label.Width,
                label.Height));
        }

        _visual.SetSceneLabels(labels);
    }

    private void ApplyCursor()
    {
        var toolbar = _game.Toolbar;
        _visual.SetCursorFeedback(new CursorFeedback(
            ResolveCursorKey(),
            toolbar.ActiveVerbName,
            toolbar.ActiveToolName,
            toolbar.HasActiveTool));
    }

    private string? ResolveCursorKey()
    {
        if (_pointerOutsideScene)
        {
            return null;
        }

        if (_game.Inventory.IsOpen)
        {
            if (_game.Inventory.IsLookMode)
            {
                return _game.Inventory.LookModeIconKey;
            }

            return _game.Inventory.ActiveToolKey is null
                ? _game.Inventory.SelectModeIconKey
                : _game.Toolbar.CursorKey;
        }

        if (!_game.CanAcceptGameplayInput)
        {
            return null;
        }

        return _hoverCursorKey ?? _game.Toolbar.CursorKey;
    }

    private void OnScenePointerMoved(ScenePointer pointer) => UpdateHover(pointer);

    private void UpdateHover(ScenePointer pointer)
    {
        _lastPointer = pointer;
        RefreshHoverState();
        ApplyCursor();
    }

    private void RefreshHoverState()
    {
        if (_lastPointer is not { } pointer ||
            pointer.ViewportWidth <= 0 ||
            pointer.ViewportHeight <= 0)
        {
            _hoverCursorKey = null;
            _pointerOutsideScene = false;
            return;
        }

        var inside = pointer.X >= 0 &&
                     pointer.Y >= 0 &&
                     pointer.X <= pointer.ViewportWidth &&
                     pointer.Y <= pointer.ViewportHeight;
        _pointerOutsideScene = !inside;
        if (!inside || !_game.CanAcceptGameplayInput)
        {
            _hoverCursorKey = null;
            return;
        }

        var mapped = SceneCoordinateMapper.MapToScene(
            pointer.X,
            pointer.Y,
            pointer.ViewportWidth,
            pointer.ViewportHeight,
            _game.Scene.SceneWidth,
            _game.Scene.SceneHeight);
        _hoverCursorKey = _game.Scene.FindHotspotCursorKeyAt(mapped.X, mapped.Y);
    }

    private void ApplyInputEnabled() => _visual.SetInputEnabled(_game.CanAcceptGameplayInput);

    private void OnScenePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(SceneViewModel.CurrentSceneKey)
            or nameof(SceneViewModel.SceneName)
            or nameof(SceneViewModel.BackgroundKey))
        {
            ApplyHeader();
            if (e.PropertyName == nameof(SceneViewModel.CurrentSceneKey))
            {
                RefreshHoverState();
                ApplyCursor();
            }

            return;
        }

        if (e.PropertyName is nameof(SceneViewModel.SceneWidth) or nameof(SceneViewModel.SceneHeight))
        {
            _visual.SetSceneExtent(_game.Scene.SceneWidth, _game.Scene.SceneHeight);
            return;
        }

        if (e.PropertyName == nameof(SceneViewModel.Hotspots))
        {
            ApplyHotspots();
            RefreshHoverState();
            ApplyCursor();
            return;
        }

        if (e.PropertyName == nameof(SceneViewModel.Sprites))
        {
            ApplySprites();
            return;
        }

        if (e.PropertyName == nameof(SceneViewModel.Labels))
        {
            ApplyLabels();
            return;
        }

        if (e.PropertyName == nameof(SceneViewModel.Actors))
        {
            ApplyActors();
            RefreshHoverState();
            ApplyCursor();
            return;
        }

        if (e.PropertyName is nameof(SceneViewModel.HeroX)
            or nameof(SceneViewModel.HeroY)
            or nameof(SceneViewModel.HeroFacingKey)
            or nameof(SceneViewModel.HeroAnimationKey)
            or nameof(SceneViewModel.HeroFrameKeys)
            or nameof(SceneViewModel.HeroVisible)
            or nameof(SceneViewModel.HeroIsMoving))
        {
            ApplyHero();
            if (e.PropertyName is nameof(SceneViewModel.HeroX)
                or nameof(SceneViewModel.HeroY)
                or nameof(SceneViewModel.HeroVisible))
            {
                RefreshHoverState();
                ApplyCursor();
            }
        }
    }

    private void OnToolbarPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ToolbarViewModel.CursorKey)
            or nameof(ToolbarViewModel.ActiveVerbName)
            or nameof(ToolbarViewModel.ActiveToolName)
            or nameof(ToolbarViewModel.HasActiveTool))
        {
            ApplyCursor();
        }
    }

    private void OnInventoryPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(InventoryViewModel.IsOpen)
            or nameof(InventoryViewModel.Mode)
            or nameof(InventoryViewModel.ActiveToolKey))
        {
            RefreshHoverState();
            ApplyCursor();
        }
    }

    private void OnGamePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(GameViewModel.InputLocked)
            or nameof(GameViewModel.CanAcceptGameplayInput)
            or nameof(GameViewModel.IsMenuOpen)
            or nameof(GameViewModel.HasBlockingOverlay)
            or nameof(GameViewModel.IsBusy)
            or nameof(GameViewModel.IsEnded))
        {
            ApplyInputEnabled();
            RefreshHoverState();
            ApplyCursor();
        }
    }

    private void OnSceneClicked(ScenePointer pointer) =>
        ClickViewport(pointer.X, pointer.Y, pointer.ViewportWidth, pointer.ViewportHeight);
}
