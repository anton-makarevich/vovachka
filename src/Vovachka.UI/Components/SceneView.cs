using Gum.DataTypes;
using Gum.Forms.Controls;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum scene/room component rendering backgrounds, sprites, the hero, and hotspot regions.</summary>
public sealed class SceneView : ISceneVisual
{
    private const double HeroWalkFrameSeconds = 0.12;
    private const string HeroImageName = "Hero";
    private readonly Panel _root;
    private readonly Panel _sceneCanvas;
    private readonly Image _background;
    private readonly Panel _spriteLayer;
    private readonly Panel _foregroundSpriteLayer;
    private readonly Panel _labelLayer;
    private readonly Panel _actorLayer;
    private readonly Panel _hotspotLayer;
    private readonly Image _hero;
    private readonly Label _sceneName;
    private readonly Label _cursorLabel;
    private readonly List<Panel> _hotspotRegions = [];
    private readonly List<(Image Image, Panel Layer)> _spriteImages = [];
    private readonly List<int> _spriteFrameIndexes = [];
    private readonly List<double> _spriteFrameElapsed = [];
    private readonly List<Label> _labelViews = [];
    private readonly List<ActorImage> _actorImages = [];
    private readonly List<Image> _characterOrder = [];
    private readonly List<double> _characterOrderFeet = [];
    private IReadOnlyList<HotspotVisualState> _hotspots = [];
    private IReadOnlyList<SceneSpriteVisualState> _sprites = [];
    private IReadOnlyList<SceneLabelVisualState> _labels = [];
    private HeroVisualState? _heroState;
    private IReadOnlyList<string> _heroFrameKeys = [];
    private string _heroAnimationKey = string.Empty;
    private int _heroFrameIndex;
    private double _heroFrameElapsed;
    private double _sceneWidth = UiStyles.SceneWidth;
    private double _sceneHeight = UiStyles.SceneHeight;
    private double _sceneScale = 1;
    private (double X, double Y)? _lastPointerPosition;

    /// <summary>Creates the Gum scene visuals.</summary>
    public SceneView()
    {
        _root = new Panel
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SceneViewportWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.SceneViewportHeight
        };
        _sceneCanvas = new Panel
        {
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SceneViewportWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.SceneViewportHeight
        };
        _root.Visual.ClipsChildren = true;
        _root.AddChild(_sceneCanvas);
        _sceneCanvas.Visual.ClipsChildren = true;

        _background = new Image
        {
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SceneViewportWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.SceneViewportHeight
        };
        _background.Visual.HasEvents = true;
        _background.Visual.Click += OnBackgroundClicked;
        _sceneCanvas.AddChild(_background);

        _spriteLayer = new Panel
        {
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SceneViewportWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.SceneViewportHeight
        };
        _spriteLayer.Visual.HasEvents = false;
        _sceneCanvas.AddChild(_spriteLayer);

        _actorLayer = new Panel
        {
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SceneViewportWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.SceneViewportHeight
        };
        _actorLayer.Visual.HasEvents = false;
        _sceneCanvas.AddChild(_actorLayer);

        _hero = new Image
        {
            Name = HeroImageName,
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.Absolute,
            Width = (float)HeroFrameGeometry.FrameWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = (float)HeroFrameGeometry.FrameHeight,
            IsVisible = false
        };
        _hero.Visual.HasEvents = false;
        _actorLayer.AddChild(_hero);

        _foregroundSpriteLayer = new Panel
        {
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SceneViewportWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.SceneViewportHeight
        };
        _foregroundSpriteLayer.Visual.HasEvents = false;
        _sceneCanvas.AddChild(_foregroundSpriteLayer);

        _hotspotLayer = new Panel
        {
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SceneViewportWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.SceneViewportHeight
        };
        _hotspotLayer.Visual.HasEvents = false;
        _hotspotLayer.Visual.IsInputBlocked = true;
        _sceneCanvas.AddChild(_hotspotLayer);

        _labelLayer = new Panel
        {
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SceneViewportWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.SceneViewportHeight
        };
        _labelLayer.Visual.HasEvents = false;
        _sceneCanvas.AddChild(_labelLayer);

        _sceneName = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding,
            WidthUnits = DimensionUnitType.Absolute,
            Width = 360,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight
        };
        _root.AddChild(_sceneName);

        _cursorLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.SceneViewportHeight - UiStyles.LabelHeight - UiStyles.OverlayPadding,
            WidthUnits = DimensionUnitType.Absolute,
            Width = 360,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight
        };
        _root.AddChild(_cursorLabel);
        ApplyProjection();
    }

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _root;

    /// <summary>Current scene identifier key for host-side scene lookup.</summary>
    public string? SceneKey { get; private set; }

    /// <summary>Current cursor asset key for host-side cursor rendering.</summary>
    public string? CursorKey { get; private set; }

    /// <summary>Scale from scene-space content units to UI design units.</summary>
    public double SceneScale => _sceneScale;

    /// <inheritdoc />
    public event Action<ScenePointer>? SceneClicked;

    /// <inheritdoc />
    public event Action<ScenePointer>? ScenePointerMoved;

    /// <inheritdoc />
    public void SetSceneHeader(string sceneKey, string sceneName, string? backgroundKey)
    {
        SceneKey = sceneKey;
        _background.Source = backgroundKey ?? string.Empty;
        _sceneName.Text = sceneName;
    }

    /// <inheritdoc />
    public void SetSceneExtent(double width, double height)
    {
        if (width <= 0 || height <= 0)
        {
            return;
        }

        _sceneWidth = width;
        _sceneHeight = height;
        ApplyProjection();
    }

    /// <inheritdoc />
    public void SetHotspots(IReadOnlyList<HotspotVisualState> hotspots)
    {
        _hotspots = hotspots;
        RebuildHotspots();
    }

    /// <inheritdoc />
    public void SetSceneSprites(IReadOnlyList<SceneSpriteVisualState> sprites)
    {
        if (CanReuseSprites(sprites))
        {
            _sprites = sprites;
            ApplySpriteLayout();
            return;
        }

        _sprites = sprites;
        RebuildSprites();
    }

    /// <inheritdoc />
    public void SetSceneLabels(IReadOnlyList<SceneLabelVisualState> labels)
    {
        _labels = labels;
        RebuildLabels();
    }

    /// <inheritdoc />
    public void SetActors(IReadOnlyList<SceneActorVisualState> actors)
    {
        while (_actorImages.Count > actors.Count)
        {
            var last = _actorImages[^1];
            _actorLayer.RemoveChild(last.Image);
            _actorImages.RemoveAt(_actorImages.Count - 1);
        }

        while (_actorImages.Count < actors.Count)
        {
            var image = new Image
            {
                WidthUnits = DimensionUnitType.Absolute,
                HeightUnits = DimensionUnitType.Absolute,
                IsVisible = false
            };
            image.Visual.HasEvents = false;
            _actorLayer.AddChild(image);
            _actorImages.Add(new ActorImage(image));
        }

        for (var index = 0; index < actors.Count; index++)
        {
            var actor = actors[index];
            var state = _actorImages[index];
            if (!string.Equals(state.AnimationKey, actor.AnimationKey, StringComparison.Ordinal))
            {
                state.AnimationKey = actor.AnimationKey;
                state.FrameIndex = 0;
                state.FrameElapsed = 0;
            }

            state.State = actor;
            ApplyActorLayout(state, actor);
            ApplyActorFrame(state);
        }

        UpdateCharacterOrder();
    }

    /// <inheritdoc />
    public void SetHero(HeroVisualState hero)
    {
        if (!string.Equals(_heroAnimationKey, hero.AnimationKey, StringComparison.Ordinal))
        {
            _heroAnimationKey = hero.AnimationKey;
            _heroFrameIndex = 0;
            _heroFrameElapsed = 0;
        }

        _heroFrameKeys = hero.FrameKeys;
        if (_heroFrameKeys.Count == 0)
        {
            _hero.Source = hero.AnimationKey;
        }
        else
        {
            _heroFrameIndex %= _heroFrameKeys.Count;
            _hero.Source = _heroFrameKeys[_heroFrameIndex];
        }

        _heroState = hero;
        ApplyHeroLayout();
        UpdateCharacterOrder();
    }

    /// <inheritdoc />
    public void SetCursorFeedback(CursorFeedback feedback)
    {
        CursorKey = feedback.CursorKey;
        _cursorLabel.Text = feedback.HasActiveTool
            ? feedback.ActiveToolName ?? string.Empty
            : feedback.ActiveVerbName ?? string.Empty;
    }

    /// <inheritdoc />
    public void SetInputEnabled(bool isEnabled) => _root.IsEnabled = isEnabled;

    /// <summary>Advances hero frame playback for the elapsed time.</summary>
    public void Advance(TimeSpan delta)
    {
        AdvanceActors(delta);
        AdvanceSprites(delta);
        if (_heroState is not { IsVisible: true, IsMoving: true } ||
            _heroFrameKeys.Count < 2 ||
            delta <= TimeSpan.Zero)
        {
            _heroFrameElapsed = 0;
            return;
        }

        _heroFrameElapsed += delta.TotalSeconds;
        if (_heroFrameElapsed < HeroWalkFrameSeconds)
        {
            return;
        }

        while (_heroFrameElapsed >= HeroWalkFrameSeconds)
        {
            _heroFrameElapsed -= HeroWalkFrameSeconds;
            _heroFrameIndex = (_heroFrameIndex + 1) % _heroFrameKeys.Count;
        }

        _hero.Source = _heroFrameKeys[_heroFrameIndex];
    }

    private void AdvanceActors(TimeSpan delta)
    {
        if (delta <= TimeSpan.Zero)
        {
            return;
        }

        foreach (var actor in _actorImages)
        {
            if (actor.State is not { IsMoving: true } state ||
                state.FrameKeys.Count < 2)
            {
                actor.FrameElapsed = 0;
                continue;
            }

            actor.FrameElapsed += delta.TotalSeconds;
            if (actor.FrameElapsed < HeroWalkFrameSeconds)
            {
                continue;
            }

            while (actor.FrameElapsed >= HeroWalkFrameSeconds)
            {
                actor.FrameElapsed -= HeroWalkFrameSeconds;
                actor.FrameIndex = (actor.FrameIndex + 1) % state.FrameKeys.Count;
            }

            ApplyActorFrame(actor);
        }
    }

    private void AdvanceSprites(TimeSpan delta)
    {
        if (delta <= TimeSpan.Zero)
        {
            return;
        }

        for (var index = 0; index < _sprites.Count && index < _spriteImages.Count; index++)
        {
            var state = _sprites[index];
            if (state.FrameKeys is not { Count: > 1 } frames ||
                state.FrameDuration is not { } duration ||
                duration <= TimeSpan.Zero)
            {
                _spriteFrameElapsed[index] = 0;
                continue;
            }

            var interval = duration.TotalSeconds;
            _spriteFrameElapsed[index] += delta.TotalSeconds;
            if (_spriteFrameElapsed[index] < interval)
            {
                continue;
            }

            while (_spriteFrameElapsed[index] >= interval)
            {
                _spriteFrameElapsed[index] -= interval;
                _spriteFrameIndexes[index] = (_spriteFrameIndexes[index] + 1) % frames.Count;
            }

            ApplySpriteFrame(index);
        }
    }

    private void ApplyActorLayout(ActorImage actor, SceneActorVisualState state)
    {
        var viewport = GetViewportSize();
        var scaleX = viewport.Width / _sceneWidth;
        var scaleY = viewport.Height / _sceneHeight;
        actor.Image.Width = Math.Max(1f, (float)(state.FrameWidth * scaleX));
        actor.Image.Height = Math.Max(1f, (float)(state.FrameHeight * scaleY));
        var topLeft = SceneActorGeometry.MapTopLeft(
            state.Position,
            state.FrameWidth,
            state.FrameHeight,
            state.FootAnchorRatio);
        actor.Image.X = (float)(topLeft.X * scaleX);
        actor.Image.Y = (float)(topLeft.Y * scaleY);
    }

    private static void ApplyActorFrame(ActorImage actor)
    {
        if (actor.State is not { } state || state.FrameKeys.Count == 0)
        {
            actor.Image.IsVisible = false;
            return;
        }

        actor.Image.IsVisible = true;
        actor.Image.Source = state.FrameKeys[actor.FrameIndex % state.FrameKeys.Count];
    }

    private void ApplyProjection()
    {
        var shell = ShellLayoutProjection.Calculate(
            UiStyles.DesignWidth,
            UiStyles.DesignHeight,
            _sceneWidth,
            _sceneHeight);
        var layout = shell.SceneContent;
        _sceneScale = shell.SceneScale;
        var width = (float)layout.Width;
        var height = (float)layout.Height;
        _sceneCanvas.X = (float)layout.X;
        _sceneCanvas.Y = (float)layout.Y;
        _sceneCanvas.WidthUnits = DimensionUnitType.Absolute;
        _sceneCanvas.HeightUnits = DimensionUnitType.Absolute;
        _sceneCanvas.Width = width;
        _sceneCanvas.Height = height;
        _background.Width = width;
        _background.Height = height;
        _spriteLayer.Width = width;
        _spriteLayer.Height = height;
        _foregroundSpriteLayer.Width = width;
        _foregroundSpriteLayer.Height = height;
        _labelLayer.Width = width;
        _labelLayer.Height = height;
        _actorLayer.Width = width;
        _actorLayer.Height = height;
        _hotspotLayer.Width = width;
        _hotspotLayer.Height = height;
        _cursorLabel.Y = UiStyles.SceneViewportHeight - UiStyles.LabelHeight - UiStyles.OverlayPadding;
        RebuildHotspots();
        RebuildSprites();
        RebuildLabels();
        foreach (var actor in _actorImages)
        {
            if (actor.State is { } state)
            {
                ApplyActorLayout(actor, state);
                ApplyActorFrame(actor);
            }
        }

        ApplyHeroLayout();
        UpdateCharacterOrder();
    }

    private void UpdateCharacterOrder()
    {
        _characterOrder.Clear();
        _characterOrderFeet.Clear();
        foreach (var actor in _actorImages)
        {
            if (actor.State is not { } state)
            {
                continue;
            }

            InsertCharacterByFeet(
                actor.Image,
                state.Position.Y + (state.FrameHeight * (1 - state.FootAnchorRatio)));
        }

        var heroBottomY = _heroState is { } hero
            ? hero.Position.Y + (HeroFrameGeometry.FrameHeight * (1 - HeroFrameGeometry.FootAnchorRatio))
            : double.PositiveInfinity;
        InsertCharacterByFeet(_hero, heroBottomY);
        UiStyles.ApplyCharacterOrder(_actorLayer, _characterOrder);
    }

    private void InsertCharacterByFeet(Image image, double bottomY)
    {
        var index = _characterOrder.Count;
        while (index > 0 && bottomY < _characterOrderFeet[index - 1])
        {
            index--;
        }

        _characterOrder.Insert(index, image);
        _characterOrderFeet.Insert(index, bottomY);
    }

    private bool CanReuseSprites(IReadOnlyList<SceneSpriteVisualState> sprites)
    {
        if (_spriteImages.Count != sprites.Count || _sprites.Count != sprites.Count)
        {
            return false;
        }

        for (var index = 0; index < sprites.Count; index++)
        {
            var existing = _sprites[index];
            var sprite = sprites[index];
            var layer = sprite.AboveActors ? _foregroundSpriteLayer : _spriteLayer;
            if (!string.Equals(existing.AssetKey, sprite.AssetKey, StringComparison.Ordinal) ||
                existing.Width != sprite.Width ||
                existing.Height != sprite.Height ||
                existing.AboveActors != sprite.AboveActors ||
                existing.FrameDuration != sprite.FrameDuration ||
                !FrameKeysMatch(existing.FrameKeys, sprite.FrameKeys) ||
                !ReferenceEquals(layer, _spriteImages[index].Layer))
            {
                return false;
            }
        }

        return true;
    }

    private static bool FrameKeysMatch(IReadOnlyList<string?>? left, IReadOnlyList<string?>? right)
    {
        if (ReferenceEquals(left, right))
        {
            return true;
        }

        if (left is null || right is null || left.Count != right.Count)
        {
            return false;
        }

        for (var index = 0; index < left.Count; index++)
        {
            if (!string.Equals(left[index], right[index], StringComparison.Ordinal))
            {
                return false;
            }
        }

        return true;
    }

    private void ApplySpriteLayout()
    {
        for (var index = 0; index < _sprites.Count; index++)
        {
            var sprite = _sprites[index];
            var image = _spriteImages[index].Image;
            image.X = (float)(sprite.Position.X * _sceneScale);
            image.Y = (float)(sprite.Position.Y * _sceneScale);
        }
    }

    private void RebuildSprites()
    {
        foreach (var entry in _spriteImages)
        {
            entry.Layer.RemoveChild(entry.Image);
        }

        _spriteImages.Clear();
        _spriteFrameIndexes.Clear();
        _spriteFrameElapsed.Clear();
        foreach (var sprite in _sprites)
        {
            var image = new Image
            {
                X = (float)(sprite.Position.X * _sceneScale),
                Y = (float)(sprite.Position.Y * _sceneScale),
                WidthUnits = DimensionUnitType.Absolute,
                Width = Math.Max(1f, (float)(sprite.Width * _sceneScale)),
                HeightUnits = DimensionUnitType.Absolute,
                Height = Math.Max(1f, (float)(sprite.Height * _sceneScale))
            };
            image.Visual.HasEvents = false;
            var layer = sprite.AboveActors ? _foregroundSpriteLayer : _spriteLayer;
            _spriteImages.Add((image, layer));
            _spriteFrameIndexes.Add(0);
            _spriteFrameElapsed.Add(0);
            layer.AddChild(image);
            ApplySpriteFrame(_spriteImages.Count - 1);
        }
    }

    private void ApplySpriteFrame(int index)
    {
        var state = _sprites[index];
        var image = _spriteImages[index].Image;
        if (state.FrameKeys is not { Count: > 0 } frames)
        {
            image.IsVisible = true;
            image.Source = state.AssetKey;
            return;
        }

        var frameKey = frames[_spriteFrameIndexes[index] % frames.Count];
        if (string.IsNullOrEmpty(frameKey))
        {
            image.IsVisible = false;
            return;
        }

        image.IsVisible = true;
        image.Source = frameKey;
    }

    private void RebuildLabels()
    {
        foreach (var label in _labelViews)
        {
            _labelLayer.RemoveChild(label);
        }

        _labelViews.Clear();
        foreach (var label in _labels)
        {
            var view = new Label
            {
                X = (float)(label.Position.X * _sceneScale),
                Y = (float)(label.Position.Y * _sceneScale),
                WidthUnits = DimensionUnitType.Absolute,
                Width = Math.Max(1f, (float)(label.Width * _sceneScale)),
                HeightUnits = DimensionUnitType.Absolute,
                Height = Math.Max(1f, (float)(label.Height * _sceneScale)),
                Text = label.Text
            };
            UiStyles.ApplySceneLabelStyle(view);
            view.Visual.HasEvents = false;
            _labelViews.Add(view);
            _labelLayer.AddChild(view);
        }
    }

    private void RebuildHotspots()
    {
        foreach (var region in _hotspotRegions)
        {
            _hotspotLayer.RemoveChild(region);
        }

        _hotspotRegions.Clear();
        foreach (var hotspot in _hotspots.OrderBy(item => item.Priority))
        {
            var bounds = GetBounds(hotspot.ShapePoints);
            var region = new Panel
            {
                X = (float)(bounds.X * _sceneScale),
                Y = (float)(bounds.Y * _sceneScale),
                WidthUnits = DimensionUnitType.Absolute,
                Width = Math.Max(1f, (float)(bounds.Width * _sceneScale)),
                HeightUnits = DimensionUnitType.Absolute,
                Height = Math.Max(1f, (float)(bounds.Height * _sceneScale)),
                IsVisible = hotspot.IsVisible,
                IsEnabled = hotspot.IsEnabled
            };
            region.Visual.HasEvents = false;
            region.Visual.IsInputBlocked = true;
            _hotspotRegions.Add(region);
            _hotspotLayer.AddChild(region);
        }
    }

    private void ApplyHeroLayout()
    {
        if (_heroState is not { } hero)
        {
            _hero.IsVisible = false;
            return;
        }

        _hero.IsVisible = hero.IsVisible;
        var viewport = GetViewportSize();
        _hero.Width = (float)(HeroFrameGeometry.FrameWidth / _sceneWidth * viewport.Width);
        _hero.Height = (float)(HeroFrameGeometry.FrameHeight / _sceneHeight * viewport.Height);
        var topLeft = HeroSpriteLayout.MapTopLeft(
            hero.Position,
            _sceneWidth,
            _sceneHeight,
            viewport.Width,
            viewport.Height);
        _hero.X = (float)topLeft.X;
        _hero.Y = (float)topLeft.Y;
    }

    private void OnBackgroundClicked(object? sender, EventArgs e)
    {
        var cursor = FrameworkElement.MainCursor;
        if (cursor is null)
        {
            return;
        }

        var x = cursor.XRespectingGumZoomAndBounds() - _sceneCanvas.AbsoluteLeft;
        var y = cursor.YRespectingGumZoomAndBounds() - _sceneCanvas.AbsoluteTop;
        var viewport = GetViewportSize();
        SceneClicked?.Invoke(new ScenePointer(x, y, viewport.Width, viewport.Height));
    }

    /// <summary>Polls the pointer position and raises a move event when it changes.</summary>
    public void UpdatePointerHover()
    {
        var cursor = FrameworkElement.MainCursor;
        if (cursor is null)
        {
            return;
        }

        var x = cursor.XRespectingGumZoomAndBounds() - _sceneCanvas.AbsoluteLeft;
        var y = cursor.YRespectingGumZoomAndBounds() - _sceneCanvas.AbsoluteTop;
        if (_lastPointerPosition is { } last &&
            Math.Abs(last.X - x) < 0.01 &&
            Math.Abs(last.Y - y) < 0.01)
        {
            return;
        }

        _lastPointerPosition = (x, y);
        var viewport = GetViewportSize();
        ScenePointerMoved?.Invoke(new ScenePointer(x, y, viewport.Width, viewport.Height));
    }

    private (double Width, double Height) GetViewportSize()
    {
        var width = _sceneCanvas.ActualWidth > 0 ? _sceneCanvas.ActualWidth : _sceneCanvas.Width;
        var height = _sceneCanvas.ActualHeight > 0 ? _sceneCanvas.ActualHeight : _sceneCanvas.Height;
        return (width, height);
    }

    private sealed class ActorImage
    {
        internal ActorImage(Image image)
        {
            Image = image;
        }

        internal Image Image { get; }

        internal SceneActorVisualState? State { get; set; }

        internal string? AnimationKey { get; set; }

        internal int FrameIndex { get; set; }

        internal double FrameElapsed { get; set; }
    }


    private static (double X, double Y, double Width, double Height) GetBounds(
        IReadOnlyList<SceneCoordinate> points)
    {
        if (points.Count == 0)
        {
            return (0, 0, 0, 0);
        }

        var minX = double.MaxValue;
        var minY = double.MaxValue;
        var maxX = double.MinValue;
        var maxY = double.MinValue;
        foreach (var point in points)
        {
            minX = Math.Min(minX, point.X);
            minY = Math.Min(minY, point.Y);
            maxX = Math.Max(maxX, point.X);
            maxY = Math.Max(maxY, point.Y);
        }

        return (minX, minY, maxX - minX, maxY - minY);
    }
}
