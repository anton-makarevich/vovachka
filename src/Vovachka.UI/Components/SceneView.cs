using Gum.DataTypes;
using Gum.Forms.Controls;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum scene/room component with placeholder background, hero, and hotspot regions.</summary>
public sealed class SceneView : ISceneVisual
{
    private readonly Panel _root;
    private readonly Panel _sceneCanvas;
    private readonly Image _background;
    private readonly Panel _hotspotLayer;
    private readonly Image _hero;
    private readonly Label _sceneName;
    private readonly Label _cursorLabel;
    private readonly List<Panel> _hotspotRegions = [];
    private IReadOnlyList<HotspotVisualState> _hotspots = [];
    private HeroVisualState? _heroState;
    private double _sceneWidth = UiStyles.DesignWidth;
    private double _sceneHeight = UiStyles.DesignHeight;
    private double _sceneScale = 1;

    /// <summary>Creates the Gum scene visuals.</summary>
    public SceneView()
    {
        _root = new Panel
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.DesignWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.DesignHeight
        };
        _sceneCanvas = new Panel
        {
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.DesignWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.DesignHeight
        };
        _root.AddChild(_sceneCanvas);

        _background = new Image
        {
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.DesignWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.DesignHeight
        };
        _background.Visual.HasEvents = true;
        _background.Visual.Click += OnBackgroundClicked;
        _sceneCanvas.AddChild(_background);

        _hero = new Image
        {
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.Absolute,
            Width = (float)HeroSpriteLayout.FrameWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = (float)HeroSpriteLayout.FrameHeight,
            IsVisible = false
        };
        _hero.Visual.HasEvents = false;
        _sceneCanvas.AddChild(_hero);

        _hotspotLayer = new Panel
        {
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.DesignWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.DesignHeight
        };
        _hotspotLayer.Visual.HasEvents = false;
        _hotspotLayer.Visual.IsInputBlocked = true;
        _sceneCanvas.AddChild(_hotspotLayer);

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
            Y = UiStyles.DesignHeight - UiStyles.LabelHeight - UiStyles.OverlayPadding,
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
    public void SetHero(HeroVisualState hero)
    {
        _heroState = hero;
        ApplyHeroLayout();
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

    private void ApplyProjection()
    {
        var layout = SceneViewportProjection.Fit(
            UiStyles.DesignWidth,
            UiStyles.DesignHeight,
            _sceneWidth,
            _sceneHeight);
        _sceneScale = layout.Scale;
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
        _hotspotLayer.Width = width;
        _hotspotLayer.Height = height;
        _cursorLabel.Y = UiStyles.DesignHeight - UiStyles.LabelHeight - UiStyles.OverlayPadding;
        RebuildHotspots();
        ApplyHeroLayout();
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

        _hero.Source = hero.AnimationKey;
        _hero.IsVisible = hero.IsVisible;
        var viewport = GetViewportSize();
        _hero.Width = (float)(HeroSpriteLayout.FrameWidth / _sceneWidth * viewport.Width);
        _hero.Height = (float)(HeroSpriteLayout.FrameHeight / _sceneHeight * viewport.Height);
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

    private (double Width, double Height) GetViewportSize()
    {
        var width = _sceneCanvas.ActualWidth > 0 ? _sceneCanvas.ActualWidth : _sceneCanvas.Width;
        var height = _sceneCanvas.ActualHeight > 0 ? _sceneCanvas.ActualHeight : _sceneCanvas.Height;
        return (width, height);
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
