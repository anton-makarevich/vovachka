using Sanet.Vovachka.UI.Binding;

namespace Sanet.Vovachka.UI.Tests;

public class CursorPixelBoundsTests
{
    [Theory]
    [InlineData(0, 0, 32, 32, 32)]
    [InlineData(1, 2, 29, 29, 28)]
    [InlineData(7, 1, 31, 24, 24)]
    public void Width_WithExclusiveRightEdge_ReturnsRightMinusLeft(
        int left,
        int top,
        int right,
        int bottom,
        int expectedWidth)
    {
        var bounds = new CursorPixelBounds(left, top, right, bottom);

        bounds.Width.ShouldBe(expectedWidth);
    }

    [Theory]
    [InlineData(0, 0, 32, 32, 32)]
    [InlineData(1, 2, 29, 29, 27)]
    [InlineData(7, 1, 31, 24, 23)]
    public void Height_WithExclusiveBottomEdge_ReturnsBottomMinusTop(
        int left,
        int top,
        int right,
        int bottom,
        int expectedHeight)
    {
        var bounds = new CursorPixelBounds(left, top, right, bottom);

        bounds.Height.ShouldBe(expectedHeight);
    }

    [Fact]
    public void WidthAndHeight_ForEveryRecoveredCursorAsset_AreWithinSourceTexture()
    {
        foreach (var asset in CursorLayout.Assets)
        {
            asset.OpaqueBounds.Width.ShouldBeGreaterThan(0);
            asset.OpaqueBounds.Width.ShouldBeLessThanOrEqualTo(CursorLayout.SourcePixelSize);
            asset.OpaqueBounds.Height.ShouldBeGreaterThan(0);
            asset.OpaqueBounds.Height.ShouldBeLessThanOrEqualTo(CursorLayout.SourcePixelSize);
        }
    }
}
