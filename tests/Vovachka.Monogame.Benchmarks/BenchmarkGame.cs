using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Sanet.Vovachka.Monogame.Benchmarks;

/// <summary>
/// Minimal MonoGame game used by the desktop-head smoke benchmark. It renders a deterministic
/// set of sprites into an offscreen render target while running the standard update/draw path.
/// Replace or extend it once the shared MonoGame renderer owns a real game/bootstrap.
/// </summary>
internal sealed class BenchmarkGame : Microsoft.Xna.Framework.Game
{
    private const int BackBufferWidth = 320;
    private const int BackBufferHeight = 180;

    private readonly GraphicsDeviceManager _graphics;
    private readonly int _spriteCount;
    private readonly Vector2[] _positions;
    private readonly Color[] _colors;
    private SpriteBatch? _spriteBatch;
    private Texture2D? _pixel;
    private RenderTarget2D? _renderTarget;
    private float _phase;

    public BenchmarkGame(int spriteCount)
    {
        _spriteCount = spriteCount;
        _positions = CreatePositions(spriteCount);
        _colors = CreateColors(spriteCount);

        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = BackBufferWidth,
            PreferredBackBufferHeight = BackBufferHeight,
            SynchronizeWithVerticalRetrace = false,
            IsFullScreen = false
        };

        IsFixedTimeStep = false;
        InactiveSleepTime = TimeSpan.Zero;
        IsMouseVisible = false;
        Window.Title = "Vovachka MonoGame benchmark";
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
        _renderTarget = new RenderTarget2D(GraphicsDevice, BackBufferWidth, BackBufferHeight);
    }

    protected override void Update(GameTime gameTime)
    {
        _phase = (_phase + 1f) % 360f;
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        if (_spriteBatch is null || _pixel is null || _renderTarget is null)
        {
            base.Draw(gameTime);
            return;
        }

        GraphicsDevice.SetRenderTarget(_renderTarget);
        GraphicsDevice.Clear(new Color(24, 32, 48));

        _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp);
        for (var index = 0; index < _spriteCount; index++)
        {
            var offset = MathF.Sin((_phase + index * 0.25f) * MathF.PI / 180f) * 4f;
            var position = _positions[index] + new Vector2(offset, 0f);
            var rotation = (_phase + index) * 0.01f;
            var scale = 2f + (index & 3);
            _spriteBatch.Draw(
                _pixel,
                position,
                null,
                _colors[index],
                rotation,
                Vector2.Zero,
                scale,
                SpriteEffects.None,
                0f);
        }

        _spriteBatch.End();
        GraphicsDevice.SetRenderTarget(null);
        base.Draw(gameTime);
    }

    protected override void UnloadContent()
    {
        _renderTarget?.Dispose();
        _pixel?.Dispose();
        _spriteBatch?.Dispose();
        _renderTarget = null;
        _pixel = null;
        _spriteBatch = null;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            UnloadContent();
        }

        base.Dispose(disposing);
    }

    private static Vector2[] CreatePositions(int count)
    {
        var positions = new Vector2[count];
        var state = 0x12345678u;
        for (var index = 0; index < count; index++)
        {
            var x = NextValue(ref state) % BackBufferWidth;
            var y = NextValue(ref state) % BackBufferHeight;
            positions[index] = new Vector2(x, y);
        }

        return positions;
    }

    private static Color[] CreateColors(int count)
    {
        var colors = new Color[count];
        for (var index = 0; index < count; index++)
        {
            colors[index] = new Color(
                (byte)(48 + index * 53 % 192),
                (byte)(64 + index * 97 % 160),
                (byte)(96 + index * 193 % 144));
        }

        return colors;
    }

    private static uint NextValue(ref uint state)
    {
        state = unchecked(state * 1664525u + 1013904223u);
        return state >> 8;
    }
}
