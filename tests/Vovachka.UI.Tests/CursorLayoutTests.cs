using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;
using GameAssetKeys = Sanet.Vovachka.Game.Ids.Assets;

namespace Sanet.Vovachka.UI.Tests;

public class CursorLayoutTests
{
    private static readonly (string Key, CursorPixelBounds Bounds, CursorHotspot Hotspot)[] ExpectedCursors =
    [
        (GameAssetKeys.BagIcon, new CursorPixelBounds(1, 2, 29, 29), new CursorHotspot(15, 15.5)),
        (GameAssetKeys.LetterIcon, new CursorPixelBounds(0, 0, 32, 32), new CursorHotspot(16, 16)),
        (GameAssetKeys.HammerIcon, new CursorPixelBounds(0, 0, 31, 31), new CursorHotspot(15.5, 15.5)),
        (GameAssetKeys.WalletIcon, new CursorPixelBounds(4, 4, 29, 29), new CursorHotspot(16.5, 16.5)),
        (GameAssetKeys.KeyIcon, new CursorPixelBounds(7, 1, 31, 24), new CursorHotspot(19, 12.5)),
        (GameAssetKeys.PencilIcon, new CursorPixelBounds(0, 0, 32, 32), new CursorHotspot(16, 16)),
        (GameAssetKeys.BreadIcon, new CursorPixelBounds(4, 13, 27, 25), new CursorHotspot(15.5, 19)),
        (GameAssetKeys.BatonIcon, new CursorPixelBounds(4, 10, 28, 25), new CursorHotspot(16, 17.5)),
        (GameAssetKeys.MilkIcon, new CursorPixelBounds(7, 0, 26, 32), new CursorHotspot(16.5, 16)),
        (GameAssetKeys.ColaIcon, new CursorPixelBounds(9, 0, 25, 32), new CursorHotspot(17, 16)),
        (GameAssetKeys.SausageIcon, new CursorPixelBounds(0, 10, 32, 30), new CursorHotspot(16, 20)),
        (GameAssetKeys.MoonshineIcon, new CursorPixelBounds(7, 0, 26, 32), new CursorHotspot(16.5, 16)),
        (GameAssetKeys.VitaminsIcon, new CursorPixelBounds(0, 4, 30, 29), new CursorHotspot(15, 16.5)),
        (GameAssetKeys.AspirinIcon, new CursorPixelBounds(0, 4, 30, 29), new CursorHotspot(15, 16.5)),
        (GameAssetKeys.SleepingPillsIcon, new CursorPixelBounds(0, 4, 30, 29), new CursorHotspot(15, 16.5)),
        (GameAssetKeys.StickNailsIcon, new CursorPixelBounds(0, 0, 32, 32), new CursorHotspot(16, 16)),
        (GameAssetKeys.WalkCursor, new CursorPixelBounds(1, 0, 32, 30), new CursorHotspot(16.5, 15)),
        (GameAssetKeys.UseCursor, new CursorPixelBounds(0, 3, 32, 32), new CursorHotspot(16, 17.5)),
        (GameAssetKeys.LookCursor, new CursorPixelBounds(0, 4, 32, 27), new CursorHotspot(16, 15.5)),
        (GameAssetKeys.PipeCursor, new CursorPixelBounds(2, 0, 32, 32), new CursorHotspot(17, 16))
    ];

    [Fact]
    public void Assets_CoversEveryRecoveredCursorKey()
    {
        CursorLayout.SourcePixelSize.ShouldBe(32);
        CursorLayout.LogicalSize.ShouldBe(64);
        CursorLayout.Assets.Select(asset => asset.Key)
            .ShouldBe(ExpectedCursors.Select(cursor => cursor.Key), ignoreOrder: true);
    }

    [Fact]
    public void Assets_MatchesRecoveredOpaqueBoundsAndHotspots()
    {
        foreach (var expected in ExpectedCursors)
        {
            CursorLayout.TryGet(expected.Key, out var layout).ShouldBeTrue();
            layout.Key.ShouldBe(expected.Key);
            layout.OpaqueBounds.ShouldBe(expected.Bounds);
            layout.Hotspot.ShouldBe(expected.Hotspot);
        }
    }

    [Fact]
    public void Hotspots_AreInsideOpaqueBoundsAndNotTopLeftCorner_ForEveryCursor()
    {
        foreach (var layout in CursorLayout.Assets)
        {
            var pixelX = (int)Math.Floor(layout.Hotspot.X);
            var pixelY = (int)Math.Floor(layout.Hotspot.Y);
            layout.OpaqueBounds.ContainsPixel(pixelX, pixelY).ShouldBeTrue(
                $"{layout.Key} hotspot ({layout.Hotspot.X}, {layout.Hotspot.Y}) must land on opaque artwork.");
            (pixelX != 0 || pixelY != 0).ShouldBeTrue(
                $"{layout.Key} hotspot must not be at the transparent top-left corner.");
            layout.Hotspot.ShouldBe(layout.OpaqueBounds.Center);
        }
    }

    [Fact]
    public void CalculateDrawBounds_BaseScale_AlignsHotspotWithPointer()
    {
        foreach (var layout in CursorLayout.Assets)
        {
            var bounds = layout.CalculateDrawBounds(400, 300, 1, 1);

            bounds.Width.ShouldBe(CursorLayout.LogicalSize);
            bounds.Height.ShouldBe(CursorLayout.LogicalSize);
            AssertHotspotAligned(layout, bounds, 400, 300);
            AssertPointerInsideOpaqueDrawBounds(layout, bounds, 400, 300);
        }
    }

    [Fact]
    public void CalculateDrawBounds_ShellLayoutScales_HotspotStaysOnPointerForWidescreenAndLetterboxedWindows()
    {
        var cases = new[]
        {
            (Layout: ShellLayoutProjection.Calculate(
                UiStyles.DesignWidth,
                UiStyles.DesignHeight,
                UiStyles.SceneWidth,
                UiStyles.SceneHeight), ExpectedSize: 64),
            (Layout: ShellLayoutProjection.Calculate(
                1600,
                900,
                UiStyles.SceneWidth,
                UiStyles.SceneHeight), ExpectedSize: 72),
            (Layout: ShellLayoutProjection.Calculate(
                1024,
                768,
                UiStyles.SceneWidth,
                UiStyles.SceneHeight), ExpectedSize: 51),
            (Layout: ShellLayoutProjection.Calculate(
                UiStyles.DesignWidth,
                UiStyles.DesignHeight,
                1100,
                900), ExpectedSize: 57)
        };

        foreach (var testCase in cases)
        {
            foreach (var layout in CursorLayout.Assets)
            {
                var bounds = layout.CalculateDrawBounds(
                    500,
                    400,
                    testCase.Layout.SceneScale,
                    testCase.Layout.ShellScale);

                bounds.Width.ShouldBe(testCase.ExpectedSize);
                bounds.Height.ShouldBe(testCase.ExpectedSize);
                AssertHotspotAligned(layout, bounds, 500, 400);
                AssertPointerInsideOpaqueDrawBounds(layout, bounds, 500, 400);
            }
        }
    }

    [Fact]
    public void CalculateDrawBounds_InvalidScales_FallBackToLogicalSize()
    {
        var layout = CursorLayout.Resolve(GameAssetKeys.LookCursor);

        var bounds = layout.CalculateDrawBounds(100, 100, double.NaN, 0);

        bounds.Width.ShouldBe(CursorLayout.LogicalSize);
        bounds.Height.ShouldBe(CursorLayout.LogicalSize);
        AssertHotspotAligned(layout, bounds, 100, 100);
    }

    [Fact]
    public void Resolve_UnknownKey_ReturnsCenteredFallback()
    {
        var fallback = CursorLayout.Resolve("item.unrecovered.icon");

        fallback.OpaqueBounds.ShouldBe(new CursorPixelBounds(0, 0, 32, 32));
        fallback.Hotspot.ShouldBe(new CursorHotspot(16, 16));
        CursorLayout.TryGet(null, out var missing).ShouldBeFalse();
        missing.ShouldBe(CursorLayout.Fallback);
    }

    [Fact]
    public void CalculateDrawBounds_WithLetterboxedShell_KeepsPointerSceneMappingAligned()
    {
        var shell = ShellLayoutProjection.Calculate(
            1024,
            768,
            UiStyles.SceneWidth,
            UiStyles.SceneHeight);
        var layout = CursorLayout.Resolve(GameAssetKeys.UseCursor);

        var scenePoint = shell.PointerMapping.MapToScene(480, 304, UiStyles.SceneWidth, UiStyles.SceneHeight);
        var bounds = layout.CalculateDrawBounds(480, 304, shell.SceneScale, shell.ShellScale);

        scenePoint.ShouldBe(new SceneCoordinate(600, 300));
        AssertHotspotAligned(layout, bounds, 480, 304);
        AssertPointerInsideOpaqueDrawBounds(layout, bounds, 480, 304);
    }

    private static void AssertHotspotAligned(
        CursorAssetLayout layout,
        LayoutRect bounds,
        int pointerX,
        int pointerY)
    {
        var pixelScale = bounds.Width / (double)CursorLayout.SourcePixelSize;
        Math.Abs(pointerX - (bounds.X + (layout.Hotspot.X * pixelScale)))
            .ShouldBeLessThanOrEqualTo(0.5);
        Math.Abs(pointerY - (bounds.Y + (layout.Hotspot.Y * pixelScale)))
            .ShouldBeLessThanOrEqualTo(0.5);
    }

    private static void AssertPointerInsideOpaqueDrawBounds(
        CursorAssetLayout layout,
        LayoutRect bounds,
        int pointerX,
        int pointerY)
    {
        var pixelScale = bounds.Width / (double)CursorLayout.SourcePixelSize;
        var opaqueLeft = bounds.X + (layout.OpaqueBounds.Left * pixelScale);
        var opaqueTop = bounds.Y + (layout.OpaqueBounds.Top * pixelScale);
        var opaqueRight = bounds.X + (layout.OpaqueBounds.Right * pixelScale);
        var opaqueBottom = bounds.Y + (layout.OpaqueBounds.Bottom * pixelScale);
        ((double)pointerX).ShouldBeGreaterThanOrEqualTo(opaqueLeft);
        ((double)pointerX).ShouldBeLessThanOrEqualTo(opaqueRight);
        ((double)pointerY).ShouldBeGreaterThanOrEqualTo(opaqueTop);
        ((double)pointerY).ShouldBeLessThanOrEqualTo(opaqueBottom);
    }
}
