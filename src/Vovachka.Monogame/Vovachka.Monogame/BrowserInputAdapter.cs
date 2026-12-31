using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.JavaScript;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;

namespace Sanet.Vovachka.Monogame;

// MonoGame's 3.8.7 browser runtime predates Emscripten 6's html5 event struct layout,
// so SDL receives malformed browser events. The browser platform adapter forwards
// DOM input through JS interop into MonoGame's managed input state instead.
internal sealed class BrowserInputAdapter : IDisposable
{
    private static readonly FieldInfo KeyboardKeysField =
        typeof(Keyboard).GetField("Keys", BindingFlags.Static | BindingFlags.NonPublic)
        ?? throw new MissingFieldException(typeof(Keyboard).FullName, "Keys");

    private readonly GameWindow _window;
    private string? _lastKeys;
    private bool _disposed;
    private bool _failed;

    public BrowserInputAdapter(GameWindow window)
    {
        ArgumentNullException.ThrowIfNull(window);
        _window = window;
    }

    public void Sync()
    {
        if (_disposed || _failed)
        {
            return;
        }

        string snapshot;
        try
        {
            snapshot = BrowserInputInterop.Consume();
        }
        catch (JSException exception)
        {
            _failed = true;
            Debug.WriteLine($"Browser input disabled after JS interop failure: {exception.Message}");
            return;
        }

        if (string.IsNullOrEmpty(snapshot))
        {
            return;
        }

        var sections = snapshot.Split('|');
        if (sections.Length != 3)
        {
            return;
        }

        ApplyPointer(sections[0]);
        ApplyKeyboard(sections[1]);
        ApplyTouches(sections[2]);
    }

    public void Dispose()
    {
        _disposed = true;
    }

    private void ApplyPointer(string section)
    {
        var parts = section.Split(',');
        if (parts.Length != 6)
        {
            return;
        }

        if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var hasPointer) ||
            !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var x) ||
            !int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var y) ||
            !int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var buttons) ||
            !int.TryParse(parts[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out var scrollX) ||
            !int.TryParse(parts[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out var scrollY))
        {
            return;
        }

        ref var mouse = ref GetMouseState(_window);
        mouse = new MouseState(
            hasPointer != 0 ? x : mouse.X,
            hasPointer != 0 ? y : mouse.Y,
            mouse.ScrollWheelValue + scrollY,
            (buttons & 1) != 0 ? ButtonState.Pressed : ButtonState.Released,
            (buttons & 4) != 0 ? ButtonState.Pressed : ButtonState.Released,
            (buttons & 2) != 0 ? ButtonState.Pressed : ButtonState.Released,
            (buttons & 8) != 0 ? ButtonState.Pressed : ButtonState.Released,
            (buttons & 16) != 0 ? ButtonState.Pressed : ButtonState.Released,
            mouse.HorizontalScrollWheelValue + scrollX);
    }

    private void ApplyKeyboard(string section)
    {
        if (string.Equals(_lastKeys, section, StringComparison.Ordinal))
        {
            return;
        }

        var keys = (List<Keys>?)KeyboardKeysField.GetValue(null);
        if (keys is null)
        {
            return;
        }

        keys.Clear();
        if (section.Length > 0)
        {
            foreach (var token in section.Split(','))
            {
                if (int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out var keyCode))
                {
                    keys.Add((Keys)keyCode);
                }
            }
        }

        _lastKeys = section;
    }

    private void ApplyTouches(string section)
    {
        if (section.Length == 0)
        {
            return;
        }

        var touchState = GetTouchPanelState(_window);
        foreach (var touch in section.Split(';'))
        {
            var parts = touch.Split(',');
            if (parts.Length != 4 ||
                !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) ||
                !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var x) ||
                !int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var y) ||
                !int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var phase))
            {
                continue;
            }

            var state = phase switch
            {
                0 => TouchLocationState.Pressed,
                1 => TouchLocationState.Moved,
                _ => TouchLocationState.Released
            };
            AddTouchEvent(touchState, id, state, new Vector2(x, y));
        }
    }

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "MouseState")]
    private static extern ref MouseState GetMouseState(GameWindow window);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "TouchPanelState")]
    private static extern ref TouchPanelState GetTouchPanelState(GameWindow window);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "AddEvent")]
    private static extern void AddTouchEvent(
        TouchPanelState touchState,
        int id,
        TouchLocationState state,
        Vector2 position);
}

internal static partial class BrowserInputInterop
{
    [JSImport("globalThis.VovachkaWebInput.consume")]
    internal static partial string Consume();
}
