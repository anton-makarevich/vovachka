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
    private readonly Image _background;
    private readonly Panel _hotspotLayer;
    private readonly Image _hero;
    private readonly Label _sceneName;
    private readonly Label _cursorLabel;
    private readonly List<Button> _hotspotButtons = [];
    private double _sceneWidth = UiStyles.DesignWidth;
    private double _sceneHeight = UiStyles.DesignHeight;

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
        _root.AddChild(_background);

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
        _root.AddChild(_hotspotLayer);

        _hero = new Image
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = (float)HeroSpriteLayout.FrameWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = (float)HeroSpriteLayout.FrameHeight,
            IsVisible = false
        };
        _root.AddChild(_hero);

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
    }

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _root;

    /// <summary>Current scene identifier key for host-side scene lookup.</summary>
    public string? SceneKey { get; private set; }

    /// <summary>Current cursor asset key for host-side cursor rendering.</summary>
    public string? CursorKey { get; private set; }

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
        var rootWidth = (float)width;
        var rootHeight = (float)height;
        _root.WidthUnits = DimensionUnitType.Absolute;
        _root.HeightUnits = DimensionUnitType.Absolute;
        _root.Width = rootWidth;
        _root.Height = rootHeight;
        _background.Width = rootWidth;
        _background.Height = rootHeight;
        _hotspotLayer.Width = rootWidth;
        _hotspotLayer.Height = rootHeight;
        _cursorLabel.Y = rootHeight - UiStyles.LabelHeight - UiStyles.OverlayPadding;
    }

    /// <inheritdoc />
    public void SetHotspots(IReadOnlyList<HotspotVisualState> hotspots)
    {
        foreach (var button in _hotspotButtons)
        {
            _hotspotLayer.RemoveChild(button);
        }

        _hotspotButtons.Clear();
        foreach (var hotspot in hotspots.OrderBy(item => item.Priority))
        {
            var bounds = GetBounds(hotspot.ShapePoints);
            var button = new Button
            {
                X = bounds.X,
                Y = bounds.Y,
                WidthUnits = DimensionUnitType.Absolute,
                Width = Math.Max(1f, bounds.Width),
                HeightUnits = DimensionUnitType.Absolute,
                Height = Math.Max(1f, bounds.Height),
                Text = hotspot.Name ?? string.Empty,
                IsVisible = hotspot.IsVisible,
                IsEnabled = hotspot.IsEnabled
            };
            button.Visual.IsInputBlocked = true;
            _hotspotButtons.Add(button);
            _hotspotLayer.AddChild(button);
        }
    }

    /// <inheritdoc />
    public void SetHero(HeroVisualState hero)
    {
        _hero.Source = hero.AnimationKey;
        _hero.IsVisible = hero.IsVisible;
        var width = _sceneWidth > 0 ? _sceneWidth : UiStyles.DesignWidth;
        var height = _sceneHeight > 0 ? _sceneHeight : UiStyles.DesignHeight;
        var viewport = GetViewportSize();
        var scaleX = viewport.Width / width;
        var scaleY = viewport.Height / height;
        _hero.Width = (float)(HeroSpriteLayout.FrameWidth * scaleX);
        _hero.Height = (float)(HeroSpriteLayout.FrameHeight * scaleY);
        var topLeft = HeroSpriteLayout.MapTopLeft(
            hero.Position,
            width,
            height,
            viewport.Width,
            viewport.Height);
        _hero.X = (float)topLeft.X;
        _hero.Y = (float)topLeft.Y;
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

    private void OnBackgroundClicked(object? sender, EventArgs e)
    {
        var cursor = FrameworkElement.MainCursor;
        if (cursor is null)
        {
            return;
        }

        var x = cursor.XRespectingGumZoomAndBounds() - _root.AbsoluteLeft;
        var y = cursor.YRespectingGumZoomAndBounds() - _root.AbsoluteTop;
        var viewport = GetViewportSize();
        SceneClicked?.Invoke(new ScenePointer(x, y, viewport.Width, viewport.Height));
    }

    private (float Width, float Height) GetViewportSize()
    {
        var width = _root.ActualWidth > 0 ? _root.ActualWidth : _root.Width;
        var height = _root.ActualHeight > 0 ? _root.ActualHeight : _root.Height;
        return (width, height);
    }

    private static (float X, float Y, float Width, float Height) GetBounds(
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

        return ((float)minX, (float)minY, (float)(maxX - minX), (float)(maxY - minY));
    }
}
