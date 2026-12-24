using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;
using Gum;
using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Microsoft.Xna.Framework;
using Sanet.MVVM.Core.ViewModels;
using Sanet.MVVM.Core.Views;
using Sanet.MVVM.Navigation.Gum;
using Sanet.MVVM.Views.Gum;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.Monogame;

/// <summary>
/// Gum Forms navigation host for the shared MonoGame renderer. Owns the design-resolution
/// screen and overlay layers and marshals navigation work onto the game loop thread.
/// </summary>
internal sealed class MonogameGumNavigationHost : IGumNavigationHost, IDisposable
{
    private const int BackdropAlpha = 140;
    private const string OverlayPanelBackgroundName = "OverlayPanelBackground";
    private const string EventFeedEntryBackgroundName = "EventFeedEntryBackground";
    private readonly float _designWidth;
    private readonly float _designHeight;
    private readonly Panel _root;
    private readonly Panel _screenContainer;
    private readonly Panel _overlayContainer;
    private readonly List<OverlayEntry> _overlays = [];
    private readonly ConcurrentQueue<PendingOperation> _pending = new();
    private readonly object _gate = new();
    private FrameworkElement? _currentScreen;
    private volatile bool _disposed;

    /// <summary>Creates the host after <see cref="GumService"/> has been initialized.</summary>
    public MonogameGumNavigationHost()
        : this(UiStyles.DesignWidth, UiStyles.DesignHeight)
    {
    }

    /// <summary>Creates the host with explicit design dimensions after Gum initialization.</summary>
    public MonogameGumNavigationHost(float designWidth, float designHeight)
    {
        if (!GumService.Default.IsInitialized)
        {
            throw new InvalidOperationException(
                "GumService must be initialized before creating the MonoGame navigation host.");
        }

        _designWidth = designWidth;
        _designHeight = designHeight;
        _screenContainer = CreateContainer("ScreenLayer", designWidth, designHeight);
        _overlayContainer = CreateContainer("OverlayLayer", designWidth, designHeight);
        _root = CreateContainer("NavigationRoot", designWidth, designHeight);
        _screenContainer.Visual.HasEvents = false;
        _overlayContainer.Visual.HasEvents = false;
        _root.Visual.HasEvents = false;
        _root.AddChild(_screenContainer);
        _root.AddChild(_overlayContainer);
        GumService.Default.Root.AddChild(_root);
    }

    /// <inheritdoc />
    public FrameworkElement? CurrentScreen
    {
        get => _currentScreen;
        set
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (ReferenceEquals(_currentScreen, value))
            {
                return;
            }

            var previous = _currentScreen;
            if (previous is not null)
            {
                _screenContainer.RemoveChild(previous);
            }

            _currentScreen = null;
            if (value is not null)
            {
                _screenContainer.AddChild(value);
                ApplyOverlayPanelBackgrounds(value);
                _currentScreen = value;
            }
        }
    }

    /// <inheritdoc />
    public void ShowOverlay(FrameworkElement content)
    {
        ArgumentNullException.ThrowIfNull(content);
        ObjectDisposedException.ThrowIf(_disposed, this);
        var backdrop = CreateBackdrop();
        try
        {
            _overlayContainer.AddChild(backdrop);
            _overlayContainer.AddChild(content);
            ApplyOverlayPanelBackgrounds(content);
        }
        catch
        {
            TryRemoveChild(_overlayContainer, content);
            TryRemoveChild(_overlayContainer, backdrop);
            throw;
        }

        _overlays.Add(new OverlayEntry(content, backdrop));
        UpdateOverlayInputBlocking();
    }

    /// <inheritdoc />
    public void RemoveOverlay(FrameworkElement content)
    {
        ArgumentNullException.ThrowIfNull(content);
        var index = _overlays.FindIndex(entry => ReferenceEquals(entry.Content, content));
        if (index < 0)
        {
            TryRemoveChild(_overlayContainer, content);
            return;
        }

        var entry = _overlays[index];
        _overlays.RemoveAt(index);
        Exception? failure = null;
        try
        {
            _overlayContainer.RemoveChild(entry.Content);
        }
        catch (Exception exception)
        {
            failure = exception;
        }

        try
        {
            _overlayContainer.RemoveChild(entry.Backdrop);
        }
        catch (Exception exception)
        {
            failure ??= exception;
        }

        UpdateOverlayInputBlocking();
        if (failure is not null)
        {
            ExceptionDispatchInfo.Capture(failure).Throw();
        }
    }

    /// <inheritdoc />
    public Task InvokeAsync(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        lock (_gate)
        {
            if (_disposed)
            {
                return Task.FromException(new ObjectDisposedException(nameof(MonogameGumNavigationHost)));
            }

            var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            _pending.Enqueue(new PendingOperation(action, completion));
            return completion.Task;
        }
    }

    /// <summary>
    /// Runs queued navigation work on the game-loop thread. Call from Update before
    /// GumService.Update, or synchronously during startup before the first draw.
    /// </summary>
    public void ProcessPendingActions()
    {
        while (_pending.TryDequeue(out var operation))
        {
            if (_disposed)
            {
                operation.Completion.TrySetException(
                    new ObjectDisposedException(nameof(MonogameGumNavigationHost)));
                continue;
            }

            try
            {
                operation.Action();
                operation.Completion.TrySetResult();
            }
            catch (Exception exception)
            {
                operation.Completion.TrySetException(exception);
            }
        }
    }

    /// <summary>Detaches screens, removes overlay and root elements, and faults queued work.</summary>
    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
        }

        while (_pending.TryDequeue(out var operation))
        {
            operation.Completion.TrySetException(
                new ObjectDisposedException(nameof(MonogameGumNavigationHost)));
        }

        foreach (var entry in _overlays.ToArray())
        {
            DetachView(entry.Content);
            TryRemoveChild(_overlayContainer, entry.Content);
            TryRemoveChild(_overlayContainer, entry.Backdrop);
            DisposeView(entry.Content);
        }

        _overlays.Clear();
        UpdateOverlayInputBlocking();

        var currentScreen = _currentScreen;
        _currentScreen = null;
        if (currentScreen is not null)
        {
            DetachView(currentScreen);
            TryRemoveChild(_screenContainer, currentScreen);
            DisposeView(currentScreen);
        }

        TryRemoveRoot();
        GC.SuppressFinalize(this);
    }

    private Panel CreateBackdrop()
    {
        var backdrop = CreateContainer("OverlayBackdrop", _designWidth, _designHeight);
        backdrop.Visual.HasEvents = true;
        backdrop.Visual.ExposeChildrenEvents = false;
        var dim = new RectangleRuntime
        {
            Name = "OverlayBackdropDim",
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.Absolute,
            Width = _designWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = _designHeight,
            IsFilled = true,
            FillColor = Color.Black,
            FillAlpha = BackdropAlpha
        };
        backdrop.AddChild(dim);
        return backdrop;
    }

    /// <summary>Refreshes dynamic panel styles such as event feed highlight and fade state.</summary>
    internal void RefreshDynamicStyles() => ApplyOverlayPanelBackgrounds(_root);

    private static void ApplyOverlayPanelBackgrounds(FrameworkElement element)
    {
        if (element is OverlayPanel overlayPanel)
        {
            ApplyOverlayPanelBackground(overlayPanel);
        }
        else if (element is EventFeedEntryPanel eventFeedEntry)
        {
            ApplyEventFeedEntryBackground(eventFeedEntry);
        }

        if (element is Panel panel)
        {
            foreach (var child in panel.Children)
            {
                ApplyOverlayPanelBackgrounds(child);
            }
        }
    }

    private static void ApplyOverlayPanelBackground(OverlayPanel panel)
    {
        if (panel.Visual.Children.Any(child => child.Name == OverlayPanelBackgroundName))
        {
            return;
        }

        var style = OverlayPanelStyle.Default;
        var background = new RectangleRuntime
        {
            Name = OverlayPanelBackgroundName,
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.RelativeToParent,
            Width = 0,
            HeightUnits = DimensionUnitType.RelativeToParent,
            Height = 0,
            IsFilled = true,
            FillColor = ToColor(style.Fill),
            StrokeColor = ToColor(style.Border),
            StrokeWidth = style.BorderThickness,
            StrokeWidthUnits = DimensionUnitType.Absolute
        };
        panel.Visual.Children.Insert(0, background);
    }

    private static void ApplyEventFeedEntryBackground(EventFeedEntryPanel panel)
    {
        var background = panel.Visual.Children
            .OfType<RectangleRuntime>()
            .FirstOrDefault(child => child.Name == EventFeedEntryBackgroundName);
        if (background is null)
        {
            background = new RectangleRuntime
            {
                Name = EventFeedEntryBackgroundName,
                X = 0,
                Y = 0,
                WidthUnits = DimensionUnitType.RelativeToParent,
                Width = 0,
                HeightUnits = DimensionUnitType.RelativeToParent,
                Height = 0,
                IsFilled = true,
                StrokeWidthUnits = DimensionUnitType.Absolute
            };
            panel.Visual.Children.Insert(0, background);
        }

        var style = EventFeedEntryStyle.For(panel.IsNewest);
        var opacity = Math.Clamp(panel.Opacity, 0f, 1f);
        background.FillColor = WithOpacity(style.Fill, opacity);
        background.StrokeColor = WithOpacity(style.Border, opacity);
        background.StrokeWidth = style.BorderThickness;
    }

    private static Color WithOpacity(UiColor color, float opacity) =>
        new(color.R, color.G, color.B, (byte)MathF.Round(color.A * opacity));

    private static Color ToColor(UiColor color) => new(color.R, color.G, color.B, color.A);

    private static Panel CreateContainer(string name, float width, float height) =>
        new()
        {
            Name = name,
            X = 0,
            Y = 0,
            WidthUnits = DimensionUnitType.Absolute,
            Width = width,
            HeightUnits = DimensionUnitType.Absolute,
            Height = height
        };

    private void UpdateOverlayInputBlocking() =>
        _screenContainer.Visual.IsInputBlocked = _overlays.Count > 0;

    private void TryRemoveRoot()
    {
        try
        {
            if (!GumService.Default.IsInitialized)
            {
                return;
            }

            var root = GumService.Default.Root;
            if (ReferenceEquals(_root.Visual.Parent, root))
            {
                root.RemoveChild(_root);
            }
        }
        catch (Exception)
        {
            // Teardown continues even if Gum has already begun shutting down.
        }
    }

    private static void TryRemoveChild(Panel container, FrameworkElement child)
    {
        try
        {
            if (ReferenceEquals(child.Visual.Parent, container.Visual))
            {
                container.RemoveChild(child);
            }
        }
        catch (Exception)
        {
            // Teardown must continue with the remaining elements.
        }
    }

    private static void DetachView(FrameworkElement element)
    {
        try
        {
            if (element is IGumViewLifecycle lifecycle)
            {
                lifecycle.Detach();
            }
            else if (element is IBaseView { ViewModel: BaseViewModel viewModel })
            {
                viewModel.DetachHandlers();
            }
        }
        catch (Exception)
        {
            // Teardown continues even if detach fails.
        }
    }

    private static void DisposeView(FrameworkElement element)
    {
        try
        {
            (element as IDisposable)?.Dispose();
        }
        catch (Exception)
        {
            // Teardown continues even if disposal fails.
        }
    }

    private sealed record PendingOperation(Action Action, TaskCompletionSource Completion);

    private sealed record OverlayEntry(FrameworkElement Content, FrameworkElement Backdrop);
}
