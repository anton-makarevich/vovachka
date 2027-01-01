using System.Diagnostics;
using Gum;
using Gum.Forms;
using Gum.Wireframe;
using KernSmith;
using KernSmith.Gum;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using RenderingLibrary.Content;
using RenderingLibrary.Graphics.Fonts;
using Sanet.MVVM.Core.Services;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Screens;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.Monogame;

/// <summary>Shared MonoGame renderer bootstrap for the Vovachka desktop slice.</summary>
public sealed class VovachkaMonogameGame : Microsoft.Xna.Framework.Game
{
    private const int DesignWidth = (int)UiStyles.DesignWidth;
    private const int DesignHeight = (int)UiStyles.DesignHeight;
    private const string ContentDirectoryName = "Content";
    private const string CyrillicFontRange = "1024-1279";
    private const int DefaultGumFontSize = 18;
    private const int DefaultGumFontAtlasSize = 512;
    private static readonly string[] DefaultGumFontFamilies = ["Arial", "Liberation Sans"];
    private static readonly TimeSpan MaxFrameDelta = TimeSpan.FromMilliseconds(250);
    private readonly GraphicsDeviceManager _graphics;
    private readonly HostSettings _settings;
    private ServiceProvider? _services;
    private MonogameGumNavigationHost? _navigationHost;
    private GameAssetProvider? _assets;
    private GameViewModel? _cueViewModel;
    private HostCueHandler? _cueHandler;
    private MonogameInputAdapter? _inputAdapter;
    private BrowserInputAdapter? _browserInput;
    private Task? _startupNavigationTask;
    private SpriteBatch? _spriteBatch;
    private Texture2D? _pixel;
    private Texture2D? _cursorTexture;
    private RenderTarget2D? _renderTarget;
    private string? _cursorTextureKey;
    private readonly HashSet<string> _failedCursorKeys = [with(StringComparer.Ordinal)];
    private bool _contentLoaded;
    private bool _gumInitialized;
    private bool _isCustomCursorVisible;
    private bool _synchronizationContextChanged;
    private bool _disposed;
    private SynchronizationContext? _previousSynchronizationContext;

    /// <summary>Creates the shared MonoGame game with desktop-first host settings.</summary>
    public VovachkaMonogameGame()
    {
        _settings = new HostSettings();
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = _settings.WindowWidth,
            PreferredBackBufferHeight = _settings.WindowHeight,
            SynchronizeWithVerticalRetrace = true,
            IsFullScreen = false
        };
        IsFixedTimeStep = true;
        TargetElapsedTime = TimeSpan.FromSeconds(1d / 60d);
        InactiveSleepTime = TimeSpan.FromMilliseconds(50);
        IsMouseVisible = true;
        Window.Title = _settings.WindowTitle;
        Window.AllowUserResizing = !OperatingSystem.IsBrowser();
        Window.ClientSizeChanged += OnClientSizeChanged;
        Content.RootDirectory = ContentDirectoryName;
    }

    /// <inheritdoc />
    protected override void LoadContent()
    {
        base.LoadContent();
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
        _renderTarget = new RenderTarget2D(
            GraphicsDevice,
            DesignWidth,
            DesignHeight,
            false,
            SurfaceFormat.Color,
            DepthFormat.None);

        BmfcSave.AddFontRange(CyrillicFontRange);
        GumService.Default.Initialize(this, DefaultVisualsVersion.V3);
        _gumInitialized = true;
        if (OperatingSystem.IsBrowser())
        {
            RegisterBundledBrowserFont();
            GumService.Default.UseKernSmith(RasterizerBackend.StbTrueType);
        }
        else
        {
            GumService.Default.UseKernSmith();
        }
        ReplaceEmbeddedDefaultFonts();
        var previousSynchronizationContext = SynchronizationContext.Current;
        GumService.Default.UseSingleThreadedAsync();
        if (!ReferenceEquals(SynchronizationContext.Current, previousSynchronizationContext))
        {
            _previousSynchronizationContext = previousSynchronizationContext;
            _synchronizationContextChanged = true;
        }
        GraphicalUiElement.MissingFileBehavior = MissingFileBehavior.ConsumeSilently;
        GumService.Default.CanvasWidth = DesignWidth;
        GumService.Default.CanvasHeight = DesignHeight;
        GumService.Default.Renderer.Camera.Zoom = 1f;
        GumService.Default.Renderer.Camera.X = 0f;
        GumService.Default.Renderer.Camera.Y = 0f;

        _navigationHost = new MonogameGumNavigationHost(DesignWidth, DesignHeight);
        var loaderManager = LoaderManager.Self;
        var fallbackContentLoader = loaderManager.ContentLoader;
        var contentRoot = OperatingSystem.IsBrowser()
            ? "/" + ContentDirectoryName
            : Path.Combine(AppContext.BaseDirectory, ContentDirectoryName);
        _services = MonogameCompositionRoot.Build(
            GraphicsDevice,
            contentRoot,
            fallbackContentLoader,
            new MonogameApplicationExitService(this),
            _navigationHost);
        _assets = _services.GetRequiredService<GameAssetProvider>();
        loaderManager.ContentLoader = _assets;

        _cueHandler = _services.GetRequiredService<HostCueHandler>();
        var navigation = _services.GetRequiredService<INavigationService>();
        _startupNavigationTask = navigation.NavigateToViewModelAsync<MainMenuViewModel>();
        _inputAdapter = new MonogameInputAdapter();
        if (OperatingSystem.IsBrowser())
        {
            _browserInput = new BrowserInputAdapter(Window);
        }

        _contentLoaded = true;
    }

    /// <inheritdoc />
    protected override void Update(GameTime gameTime)
    {
        if (!_contentLoaded ||
            _navigationHost is null ||
            _cueHandler is null ||
            _inputAdapter is null)
        {
            base.Update(gameTime);
            return;
        }

        var delta = gameTime.ElapsedGameTime;
        if (delta < TimeSpan.Zero)
        {
            delta = TimeSpan.Zero;
        }
        else if (delta > MaxFrameDelta)
        {
            delta = MaxFrameDelta;
        }

        var speed = _settings.GameplaySpeedMultiplier;
        if (!float.IsFinite(speed) || speed <= 0f)
        {
            speed = 1f;
        }

        var scaledDelta = TimeSpan.FromTicks((long)(delta.Ticks * speed));
        _browserInput?.Sync();
        _navigationHost.ProcessPendingActions();
        ObserveStartupNavigation();
        var activeGameScreen = _navigationHost.CurrentScreen as GameScreen;
        SyncCueSubscription(activeGameScreen?.ViewModel);
        activeGameScreen?.Update(scaledDelta);
        UpdateCursorVisibility(activeGameScreen);
        _cueHandler.Update(delta);
        _inputAdapter.Update(activeGameScreen);
        UpdateCursorTransform();
        GumService.Default.Update(gameTime);
        base.Update(gameTime);
    }

    /// <inheritdoc />
    protected override void Draw(GameTime gameTime)
    {
        if (!_contentLoaded ||
            _renderTarget is null ||
            _spriteBatch is null ||
            _pixel is null ||
            _cueHandler is null)
        {
            GraphicsDevice.Clear(Color.Black);
            base.Draw(gameTime);
            return;
        }

        GraphicsDevice.SetRenderTarget(_renderTarget);
        GraphicsDevice.Viewport = new Viewport(0, 0, DesignWidth, DesignHeight);
        GraphicsDevice.Clear(new Color(20, 18, 16));
        GumService.Default.Draw();

        GraphicsDevice.SetRenderTarget(null);
        var backBufferWidth = Math.Max(1, GraphicsDevice.PresentationParameters.BackBufferWidth);
        var backBufferHeight = Math.Max(1, GraphicsDevice.PresentationParameters.BackBufferHeight);
        GraphicsDevice.Viewport = new Viewport(0, 0, backBufferWidth, backBufferHeight);
        GraphicsDevice.Clear(Color.Black);

        var layout = ViewportScaler.Calculate(backBufferWidth, backBufferHeight);
        var shake = _cueHandler.GetShakeOffset();
        var destination = new Rectangle(
            layout.Destination.X + (int)MathF.Round(shake.X),
            layout.Destination.Y + (int)MathF.Round(shake.Y),
            layout.Destination.Width,
            layout.Destination.Height);
        _spriteBatch.Begin(
            SpriteSortMode.Deferred,
            Microsoft.Xna.Framework.Graphics.BlendState.Opaque,
            SamplerState.PointClamp,
            DepthStencilState.None,
            RasterizerState.CullNone);
        _spriteBatch.Draw(_renderTarget, destination, Color.White);
        _spriteBatch.End();

        var fade = _cueHandler.TransitionAlpha;
        if (fade > 0f)
        {
            _spriteBatch.Begin(
                SpriteSortMode.Deferred,
                Microsoft.Xna.Framework.Graphics.BlendState.AlphaBlend,
                SamplerState.PointClamp,
                DepthStencilState.None,
                RasterizerState.CullNone);
            _spriteBatch.Draw(_pixel, layout.Destination, Color.Black * fade);
            _spriteBatch.End();
        }

        DrawCustomCursor(layout);
        base.Draw(gameTime);
    }

    /// <inheritdoc />
    protected override void UnloadContent()
    {
        CleanupContent();
        base.UnloadContent();
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (!_disposed)
            {
                _disposed = true;
                Window.ClientSizeChanged -= OnClientSizeChanged;
            }

            CleanupContent();
        }

        base.Dispose(disposing);
    }

    private static void RegisterBundledBrowserFont()
    {
        using var stream = typeof(GumFontGenerator).Assembly.GetManifestResourceStream(
            "KernSmith.Gum.Fonts.LiberationSans-Regular.ttf");
        if (stream is null)
        {
            return;
        }

        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        var bytes = memory.ToArray();
        foreach (var family in DefaultGumFontFamilies)
        {
            KernSmithFontCreator.RegisterFont(family, bytes);
        }
    }

    // Gum's embedded Latin-1 default fonts take precedence over KernSmith at size 18; replace them,
    // along with their Arial and Liberation Sans style variants, with Cyrillic-capable fonts.
    private static void ReplaceEmbeddedDefaultFonts()
    {
        if (CustomSetPropertyOnRenderable.InMemoryFontCreator is not KernSmithFontCreator fontCreator)
        {
            return;
        }

        foreach (var fontFamily in DefaultGumFontFamilies)
        {
            foreach (var isBold in new[] { false, true })
            {
                foreach (var isItalic in new[] { false, true })
                {
                    var fontConfig = new BmfcSave
                    {
                        FontName = fontFamily,
                        FontSize = DefaultGumFontSize,
                        IsBold = isBold,
                        IsItalic = isItalic,
                        OutputWidth = DefaultGumFontAtlasSize,
                        OutputHeight = DefaultGumFontAtlasSize
                    };
                    var fileName = Path.GetFileName(fontConfig.FontCacheFileName);
                    var cacheKey = LoaderManager.Self.CachedDisposables.Keys.FirstOrDefault(key =>
                        key.StartsWith("EmbeddedResource.", StringComparison.Ordinal) &&
                        key.EndsWith("." + fileName, StringComparison.OrdinalIgnoreCase));
                    if (cacheKey is null)
                    {
                        continue;
                    }

                    var font = fontCreator.TryCreateFont(fontConfig);
                    if (font is null)
                    {
                        continue;
                    }

                    LoaderManager.Self.AddDisposable(
                        cacheKey,
                        font,
                        LoaderManager.ExistingContentBehavior.Replace);
                }
            }
        }
    }

    private void OnClientSizeChanged(object? sender, EventArgs e)
    {
        if (_disposed || OperatingSystem.IsBrowser())
        {
            // The browser Adaptive canvas resize policy already updates the back buffer and raises this event.
            return;
        }

        var width = Math.Max(1, Window.ClientBounds.Width);
        var height = Math.Max(1, Window.ClientBounds.Height);
        if (_graphics.PreferredBackBufferWidth == width &&
            _graphics.PreferredBackBufferHeight == height)
        {
            return;
        }

        _graphics.PreferredBackBufferWidth = width;
        _graphics.PreferredBackBufferHeight = height;
        _graphics.ApplyChanges();
    }

    private void OnHostCueRequested(object? sender, HostCue cue) => _cueHandler?.Handle(cue);

    private void UpdateCursorTransform()
    {
        if (GumService.Default.Cursor is not { } cursor)
        {
            return;
        }

        var width = Math.Max(1, GraphicsDevice.PresentationParameters.BackBufferWidth);
        var height = Math.Max(1, GraphicsDevice.PresentationParameters.BackBufferHeight);
        var layout = ViewportScaler.Calculate(width, height);
        cursor.TransformMatrix = layout.CreateCursorTransform();
    }

    private void UpdateCursorVisibility(GameScreen? activeGameScreen)
    {
        var cursorKey = activeGameScreen?.CursorKey;
        _isCustomCursorVisible = TryGetCursorTexture(cursorKey) is not null;
        var showSystemCursor = !_isCustomCursorVisible;
        if (IsMouseVisible != showSystemCursor)
        {
            IsMouseVisible = showSystemCursor;
        }
    }

    private Texture2D? TryGetCursorTexture(string? cursorKey)
    {
        if (_assets is null || string.IsNullOrWhiteSpace(cursorKey) || _failedCursorKeys.Contains(cursorKey))
        {
            return null;
        }

        if (string.Equals(_cursorTextureKey, cursorKey, StringComparison.Ordinal) &&
            _cursorTexture is not null)
        {
            return _cursorTexture;
        }

        try
        {
            var texture = _assets.LoadContent<Texture2D>(cursorKey);
            _cursorTexture = texture;
            _cursorTextureKey = cursorKey;
            return texture;
        }
        catch (Exception exception)
        {
            Debug.WriteLine($"Cursor texture '{cursorKey}' could not be loaded: {exception.Message}");
            _cursorTexture = null;
            _cursorTextureKey = null;
            _failedCursorKeys.Add(cursorKey);
            return null;
        }
    }

    private void DrawCustomCursor(LetterboxViewport layout)
    {
        if (!_isCustomCursorVisible ||
            _cursorTexture is null ||
            _spriteBatch is null ||
            DesignWidth <= 0)
        {
            return;
        }

        var mouse = Mouse.GetState();
        var shellScale = layout.Destination.Width / (double)DesignWidth;
        var sceneScale = (_navigationHost?.CurrentScreen as GameScreen)?.SceneScale ?? 1d;
        var cursorBounds = CursorLayout.Resolve(_cursorTextureKey).CalculateDrawBounds(
            mouse.X,
            mouse.Y,
            sceneScale,
            shellScale);
        _spriteBatch.Begin(
            SpriteSortMode.Deferred,
            Microsoft.Xna.Framework.Graphics.BlendState.AlphaBlend,
            SamplerState.PointClamp,
            DepthStencilState.None,
            RasterizerState.CullNone);
        _spriteBatch.Draw(
            _cursorTexture,
            new Rectangle(
                (int)cursorBounds.X,
                (int)cursorBounds.Y,
                (int)cursorBounds.Width,
                (int)cursorBounds.Height),
            Color.White);
        _spriteBatch.End();
    }

    private void ObserveStartupNavigation()
    {
        var navigationTask = _startupNavigationTask;
        if (navigationTask is null || !navigationTask.IsCompleted)
        {
            return;
        }

        _startupNavigationTask = null;
        navigationTask.GetAwaiter().GetResult();
    }

    private void CleanupContent()
    {
        _contentLoaded = false;
        _startupNavigationTask = null;
        UnsubscribeCueHandler();
        _navigationHost?.Dispose();
        _navigationHost = null;
        _services?.Dispose();
        _services = null;
        if (_gumInitialized)
        {
            _gumInitialized = false;
            if (GumService.Default.IsInitialized)
            {
                GumService.Default.Uninitialize();
            }
        }

        if (_synchronizationContextChanged)
        {
            _synchronizationContextChanged = false;
            SynchronizationContext.SetSynchronizationContext(_previousSynchronizationContext);
            _previousSynchronizationContext = null;
        }

        _cueHandler = null;
        _inputAdapter = null;
        _browserInput?.Dispose();
        _browserInput = null;
        _isCustomCursorVisible = false;
        IsMouseVisible = true;
        _cursorTexture = null;
        _cursorTextureKey = null;
        _failedCursorKeys.Clear();
        _assets = null;
        _renderTarget?.Dispose();
        _renderTarget = null;
        _pixel?.Dispose();
        _pixel = null;
        _spriteBatch?.Dispose();
        _spriteBatch = null;
    }

    private void SyncCueSubscription(GameViewModel? gameViewModel)
    {
        if (ReferenceEquals(_cueViewModel, gameViewModel))
        {
            return;
        }

        UnsubscribeCueHandler();
        if (gameViewModel is null)
        {
            return;
        }

        _cueViewModel = gameViewModel;
        _cueViewModel.HostCueRequested += OnHostCueRequested;
    }

    private void UnsubscribeCueHandler()
    {
        if (_cueViewModel is null)
        {
            return;
        }

        _cueViewModel.HostCueRequested -= OnHostCueRequested;
        _cueViewModel = null;
        _cueHandler?.QueueReleaseAllChapterScopedAssets();
    }
}
