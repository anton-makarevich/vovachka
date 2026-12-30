using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Runtime;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Projects the active scene, its hotspots, and the hero into bindable UI state.</summary>
public sealed class SceneViewModel : BaseViewModel
{
    private readonly IGameSessionHost _host;
    private readonly ILocalizationService _localization;
    private readonly RelayCommand<ScenePoint> _clickScenePointCommand;
    private readonly RelayCommand<HotspotId> _clickHotspotCommand;
    private readonly RelayCommand<ScenePoint> _walkToCommand;
    private bool _isAttached;
    private SceneId _currentSceneId;
    private string _sceneName = string.Empty;
    private string? _backgroundKey;
    private double _sceneWidth;
    private double _sceneHeight;
    private ScenePoint _heroPosition;
    private Facing _heroFacing;
    private bool _heroVisible;
    private bool _heroIsMoving;
    private string _heroAnimationKey = string.Empty;
    private IReadOnlyList<string> _heroFrameKeys = [];
    private IReadOnlyList<HotspotViewModel> _hotspots = [];
    private IReadOnlyList<SceneSpriteViewModel> _sprites = [];
    private IReadOnlyList<SceneActorViewModel> _actors = [];
    private IReadOnlyList<SceneLabelViewModel> _labels = [];

    /// <summary>Creates the scene view model and projects the current session state.</summary>
    public SceneViewModel(IGameSessionHost host, ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(localization);
        _host = host;
        _localization = localization;
        _clickScenePointCommand = new RelayCommand<ScenePoint>(point => ClickScenePoint(point), _ => CanAcceptInput);
        _clickHotspotCommand = new RelayCommand<HotspotId>(id => ClickHotspot(id), _ => CanAcceptInput);
        _walkToCommand = new RelayCommand<ScenePoint>(point => WalkTo(point), _ => CanAcceptInput);
        ClickScenePointCommand = _clickScenePointCommand;
        ClickHotspotCommand = _clickHotspotCommand;
        WalkToCommand = _walkToCommand;
        RefreshFromSession();
    }

    /// <summary>Identifier of the current scene.</summary>
    public SceneId CurrentSceneId
    {
        get => _currentSceneId;
        private set
        {
            SetProperty(ref _currentSceneId, value);
            NotifyPropertyChanged(nameof(CurrentSceneKey));
        }
    }

    /// <summary>String form of the current scene identifier for UI bindings.</summary>
    public string CurrentSceneKey => _currentSceneId.Value;

    /// <summary>Localized current scene name.</summary>
    public string SceneName
    {
        get => _sceneName;
        private set => SetProperty(ref _sceneName, value);
    }

    /// <summary>Background asset key for the current scene.</summary>
    public string? BackgroundKey
    {
        get => _backgroundKey;
        private set => SetProperty(ref _backgroundKey, value);
    }

    /// <summary>Scene width in scene-space content units.</summary>
    public double SceneWidth
    {
        get => _sceneWidth;
        private set => SetProperty(ref _sceneWidth, value);
    }

    /// <summary>Scene height in scene-space content units.</summary>
    public double SceneHeight
    {
        get => _sceneHeight;
        private set => SetProperty(ref _sceneHeight, value);
    }

    /// <summary>Hotspots of the current scene with evaluated visibility and enabled state.</summary>
    public IReadOnlyList<HotspotViewModel> Hotspots
    {
        get => _hotspots;
        private set => SetProperty(ref _hotspots, value);
    }

    /// <summary>Visible scene sprites and overlays projected from content state.</summary>
    public IReadOnlyList<SceneSpriteViewModel> Sprites
    {
        get => _sprites;
        private set => SetProperty(ref _sprites, value);
    }

    /// <summary>Visible non-hero actors projected from actor state.</summary>
    public IReadOnlyList<SceneActorViewModel> Actors
    {
        get => _actors;
        private set => SetProperty(ref _actors, value);
    }

    /// <summary>Localized scene text labels positioned in scene space.</summary>
    public IReadOnlyList<SceneLabelViewModel> Labels
    {
        get => _labels;
        private set => SetProperty(ref _labels, value);
    }

    /// <summary>Current hero position in scene space.</summary>
    public ScenePoint HeroPosition
    {
        get => _heroPosition;
        private set
        {
            SetProperty(ref _heroPosition, value);
            NotifyPropertyChanged(nameof(HeroX));
            NotifyPropertyChanged(nameof(HeroY));
        }
    }

    /// <summary>Hero scene-space X coordinate for UI bindings.</summary>
    public double HeroX => _heroPosition.X;

    /// <summary>Hero scene-space Y coordinate for UI bindings.</summary>
    public double HeroY => _heroPosition.Y;

    /// <summary>Direction the hero currently faces.</summary>
    public Facing HeroFacing
    {
        get => _heroFacing;
        private set
        {
            SetProperty(ref _heroFacing, value);
            NotifyPropertyChanged(nameof(HeroFacingKey));
        }
    }

    /// <summary>String form of the hero facing direction for UI bindings.</summary>
    public string HeroFacingKey => _heroFacing switch
    {
        Facing.Left => "left",
        Facing.Right => "right",
        Facing.Up => "up",
        _ => "down"
    };

    /// <summary>Whether the hero is visible.</summary>
    public bool HeroVisible
    {
        get => _heroVisible;
        private set => SetProperty(ref _heroVisible, value);
    }

    /// <summary>Whether the hero is moving toward a target.</summary>
    public bool HeroIsMoving
    {
        get => _heroIsMoving;
        private set => SetProperty(ref _heroIsMoving, value);
    }

    /// <summary>Animation asset key derived from hero movement and facing.</summary>
    public string HeroAnimationKey
    {
        get => _heroAnimationKey;
        private set => SetProperty(ref _heroAnimationKey, value);
    }

    /// <summary>Ordered frame asset keys for the current hero animation.</summary>
    public IReadOnlyList<string> HeroFrameKeys
    {
        get => _heroFrameKeys;
        private set => SetProperty(ref _heroFrameKeys, value);
    }

    /// <summary>Command that hit-tests and interacts at a scene-space point.</summary>
    public RelayCommand<ScenePoint> ClickScenePointCommand { get; }

    /// <summary>Command that interacts with a hotspot identifier.</summary>
    public RelayCommand<HotspotId> ClickHotspotCommand { get; }

    /// <summary>Command that walks the hero to a scene-space point.</summary>
    public RelayCommand<ScenePoint> WalkToCommand { get; }

    /// <inheritdoc />
    public override void AttachHandlers()
    {
        base.AttachHandlers();
        if (_isAttached)
        {
            return;
        }

        _localization.LanguageChanged += OnLanguageChanged;
        _isAttached = true;
        RefreshLocalization();
    }

    /// <inheritdoc />
    public override void DetachHandlers()
    {
        if (_isAttached)
        {
            _localization.LanguageChanged -= OnLanguageChanged;
            _isAttached = false;
        }

        base.DetachHandlers();
    }

    /// <summary>Returns the clickable hotspot containing <paramref name="point"/>, if any.</summary>
    public HotspotViewModel? FindHotspotAt(ScenePoint point) =>
        SceneProjection.FindHotspotAt(_hotspots, point);

    /// <summary>Returns the clickable hotspot identifier at <paramref name="point"/>, if any.</summary>
    public HotspotId? HitTestHotspot(ScenePoint point) => FindHotspotAt(point)?.Id;

    /// <summary>
    /// Returns the hover cursor key of the clickable hotspot at a scene point, suppressing hotspots
    /// while the visible hero is under the pointer.
    /// </summary>
    public string? FindHotspotCursorKeyAt(double x, double y) =>
        SceneProjection.ResolveHotspotCursorKey(
            _host.Quest.Session,
            _host.Toolbar,
            HeroVisible,
            _hotspots,
            x,
            y);

    /// <summary>Resolves the interaction target at a scene-space point, preferring visible actors over hotspots.</summary>
    public InteractionTarget HitTestTarget(ScenePoint point) =>
        SceneProjection.ResolveTarget(
            _host.Quest.Session,
            _host.Toolbar,
            HeroVisible,
            _hotspots,
            point);

    /// <summary>Builds an interaction request using the active verb and tool state.</summary>
    public InteractionRequest BuildRequest(InteractionTarget target, ScenePoint? position = null)
    {
        ArgumentNullException.ThrowIfNull(target);
        var toolbar = _host.Toolbar;
        return new InteractionRequest(
            toolbar.ActiveVerbId,
            toolbar.ActiveToolId,
            target,
            position);
    }

    /// <summary>Hit-tests a scene-space point and issues the matching interaction or walk request.</summary>
    public InteractionOutcome ClickScenePoint(ScenePoint point)
    {
        if (RejectInput() is { } rejected)
        {
            return rejected;
        }

        var target = HitTestTarget(point);
        var request = BuildRequest(target, point);
        return _host.Execute(session => session.Interact(request));
    }

    /// <summary>Issues an interaction request for a hotspot using the active verb and tool.</summary>
    public InteractionOutcome ClickHotspot(HotspotId hotspot, ScenePoint? position = null)
    {
        if (RejectInput() is { } rejected)
        {
            return rejected;
        }

        var request = BuildRequest(new InteractionTarget.Hotspot(hotspot), position);
        return _host.Execute(session => session.Interact(request));
    }

    /// <summary>Walks the hero to a scene-space point.</summary>
    public InteractionOutcome WalkTo(ScenePoint point)
    {
        if (RejectInput() is { } rejected)
        {
            return rejected;
        }

        return _host.Execute(session => session.WalkTo(point));
    }

    /// <summary>Reprojects scene, hotspot, and hero state from the active session.</summary>
    public void RefreshFromSession()
    {
        var session = _host.Quest.Session;
        var projection = SceneProjection.Project(session, _host.Quest.Definition, _localization);
        CurrentSceneId = projection.CurrentSceneId;
        SceneName = projection.SceneName;
        BackgroundKey = projection.BackgroundKey;
        SceneWidth = projection.Width;
        SceneHeight = projection.Height;
        Hotspots = projection.Hotspots;
        Sprites = projection.Sprites;
        Actors = projection.Actors;
        Labels = projection.Labels;
        RefreshHeroFromSession();
    }

    internal void RaiseCommandStates()
    {
        _clickScenePointCommand.RaiseCanExecuteChanged();
        _clickHotspotCommand.RaiseCanExecuteChanged();
        _walkToCommand.RaiseCanExecuteChanged();
    }

    private bool CanAcceptInput => _host.CanAcceptGameplayInput;

    private InteractionOutcome? RejectInput()
    {
        return _host.CanAcceptGameplayInput ? null : _host.RejectInput();
    }

    internal void RefreshFrameState()
    {
        RefreshHeroFromSession();
        RefreshActorsFromSession();
    }

    internal void RefreshSpritesFromSession()
    {
        var session = _host.Quest.Session;
        var scene = _host.Quest.Definition.FindScene(session.State.CurrentScene);
        if (scene is null)
        {
            if (_sprites.Count != 0)
            {
                Sprites = [];
            }

            return;
        }

        var sprites = SceneContentProjector.BuildSprites(session, scene, _hotspots);
        if (SpritesMatch(_sprites, sprites))
        {
            return;
        }

        Sprites = sprites;
    }

    private static bool SpritesMatch(
        IReadOnlyList<SceneSpriteViewModel> current,
        IReadOnlyList<SceneSpriteViewModel> updated)
    {
        if (current.Count != updated.Count)
        {
            return false;
        }

        for (var index = 0; index < current.Count; index++)
        {
            var left = current[index];
            var right = updated[index];
            if (left.AssetKey != right.AssetKey ||
                left.Position != right.Position ||
                left.Width != right.Width ||
                left.Height != right.Height ||
                left.AboveActors != right.AboveActors)
            {
                return false;
            }
        }

        return true;
    }

    internal void RefreshActorsFromSession()
    {
        var session = _host.Quest.Session;
        var actors = SceneProjection.ProjectActors(session, _host.Quest.Definition);
        if (actors.Count == 0 && _actors.Count == 0)
        {
            return;
        }

        Actors = actors;
    }

    internal void RefreshHeroFromSession()
    {
        var session = _host.Quest.Session;
        if (!session.State.Actors.TryGetValue(session.State.Hero, out var hero))
        {
            HeroVisible = false;
            HeroIsMoving = false;
            HeroAnimationKey = string.Empty;
            HeroFrameKeys = [];
            return;
        }

        HeroPosition = hero.Position;
        HeroFacing = hero.Facing;
        HeroVisible = hero.Visible;
        HeroIsMoving = hero.MovementTarget is not null;
        var animationKey = HeroAnimationKeyBuilder.Build(hero);
        HeroAnimationKey = animationKey;
        HeroFrameKeys = HeroAnimationKeyBuilder.BuildFrames(animationKey);
    }

    private void RefreshLocalization()
    {
        var projection = SceneProjection.Project(_host.Quest.Session, _host.Quest.Definition, _localization);
        SceneName = projection.SceneName;
        Hotspots = projection.Hotspots;
        Sprites = projection.Sprites;
        Actors = projection.Actors;
        Labels = projection.Labels;
    }

    private void OnLanguageChanged(object? sender, EventArgs e) => RefreshLocalization();
}
