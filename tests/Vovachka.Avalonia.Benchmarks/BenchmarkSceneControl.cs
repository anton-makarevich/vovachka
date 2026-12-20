using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Sanet.Vovachka.Avalonia.Benchmarks;

/// <summary>
/// Deterministic synthetic control that draws a fixed scene with rectangles and lines so the
/// smoke benchmark measures the headless Skia render path without real game assets.
/// </summary>
internal sealed class BenchmarkSceneControl : Control
{
    private const int RectangleCount = 96;
    private const int LineCount = 64;

    private readonly (Rect Rect, IBrush Brush, IPen Pen)[] _rectangles;
    private readonly (Point Start, Point End, IPen Pen)[] _lines;
    private readonly IBrush _background = new SolidColorBrush(Color.FromRgb(24, 32, 48));

    public BenchmarkSceneControl(double width, double height)
    {
        Width = width;
        Height = height;

        var rectangles = new List<(Rect, IBrush, IPen)>(RectangleCount);
        var lines = new List<(Point, Point, IPen)>(LineCount);
        var state = 0x9E3779B9u;

        for (var index = 0; index < RectangleCount; index++)
        {
            var x = NextCoordinate(ref state, width);
            var y = NextCoordinate(ref state, height);
            var rectangleWidth = 4d + NextValue(ref state) % Math.Max(8d, width / 8d);
            var rectangleHeight = 4d + NextValue(ref state) % Math.Max(8d, height / 8d);
            var color = Color.FromRgb(
                (byte)(32 + index * 37 % 192),
                (byte)(48 + index * 59 % 160),
                (byte)(80 + index * 83 % 144));
            var brush = new SolidColorBrush(color, 0.75);
            var pen = new Pen(new SolidColorBrush(Colors.White, 0.35), 1);
            rectangles.Add((new Rect(x, y, rectangleWidth, rectangleHeight), brush, pen));
        }

        for (var index = 0; index < LineCount; index++)
        {
            var start = new Point(NextCoordinate(ref state, width), NextCoordinate(ref state, height));
            var end = new Point(NextCoordinate(ref state, width), NextCoordinate(ref state, height));
            var pen = new Pen(
                new SolidColorBrush(Color.FromRgb((byte)(index * 29 % 255), 220, (byte)(255 - index * 31 % 255))),
                1.5);
            lines.Add((start, end, pen));
        }

        _rectangles = rectangles.ToArray();
        _lines = lines.ToArray();
    }

    public override void Render(DrawingContext context)
    {
        var bounds = new Rect(0, 0, Width, Height);
        context.FillRectangle(_background, bounds);

        foreach (var (rect, brush, pen) in _rectangles)
        {
            context.DrawRectangle(brush, pen, rect);
        }

        foreach (var (start, end, pen) in _lines)
        {
            context.DrawLine(pen, start, end);
        }
    }

    private static double NextCoordinate(ref uint state, double extent) =>
        NextValue(ref state) % Math.Max(1d, extent);

    private static uint NextValue(ref uint state)
    {
        state = unchecked(state * 1664525u + 1013904223u);
        return state >> 8;
    }
}
