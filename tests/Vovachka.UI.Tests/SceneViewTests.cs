using Gum.Forms.Controls;
using Gum.Wireframe;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumGlobalStateCollection.Name)]
public class SceneViewTests : IDisposable
{
    private readonly ICursor _cursor = Substitute.For<ICursor>();
    private readonly SceneView _sut = new();

    public SceneViewTests()
    {
        FrameworkElement.MainCursor = _cursor;
    }

    public void Dispose()
    {
        FrameworkElement.MainCursor = null!;
    }

    [Fact]
    public void Constructor_ClipsSceneViewportAndContentToViewportBounds()
    {
        var root = _sut.Root.ShouldBeOfType<Panel>();

        root.Visual.ClipsChildren.ShouldBeTrue();
        root.Visual.Children[0].ClipsChildren.ShouldBeTrue();
    }

    [Fact]
    public void UpdatePointerHover_WhenCursorMoves_RaisesScenePointerMovedWithViewportSize()
    {
        _cursor.XRespectingGumZoomAndBounds().Returns(280f);
        _cursor.YRespectingGumZoomAndBounds().Returns(417f);
        ScenePointer? pointer = null;
        _sut.ScenePointerMoved += value => pointer = value;

        _sut.UpdatePointerHover();

        pointer.ShouldBe(new ScenePointer(280, 417, UiStyles.SceneViewportWidth, UiStyles.SceneViewportHeight));
    }

    [Fact]
    public void UpdatePointerHover_WhenCursorPositionUnchanged_RaisesScenePointerMovedOnlyOnce()
    {
        _cursor.XRespectingGumZoomAndBounds().Returns(280f);
        _cursor.YRespectingGumZoomAndBounds().Returns(417f);
        var pointers = new List<ScenePointer>();
        _sut.ScenePointerMoved += pointers.Add;

        _sut.UpdatePointerHover();
        _sut.UpdatePointerHover();

        pointers.ShouldBe([new ScenePointer(280, 417, UiStyles.SceneViewportWidth, UiStyles.SceneViewportHeight)]);
    }

    [Fact]
    public void UpdatePointerHover_WhenCursorMovesToNewPosition_RaisesScenePointerMovedWithUpdatedCoordinates()
    {
        _cursor.XRespectingGumZoomAndBounds().Returns(280f, 320f);
        _cursor.YRespectingGumZoomAndBounds().Returns(417f, 450f);
        var pointers = new List<ScenePointer>();
        _sut.ScenePointerMoved += pointers.Add;

        _sut.UpdatePointerHover();
        _sut.UpdatePointerHover();

        pointers.ShouldBe([
            new ScenePointer(280, 417, UiStyles.SceneViewportWidth, UiStyles.SceneViewportHeight),
            new ScenePointer(320, 450, UiStyles.SceneViewportWidth, UiStyles.SceneViewportHeight)
        ]);
    }

    [Fact]
    public void UpdatePointerHover_WhenNoMainCursor_DoesNotRaiseScenePointerMoved()
    {
        FrameworkElement.MainCursor = null!;
        var raised = false;
        _sut.ScenePointerMoved += _ => raised = true;

        _sut.UpdatePointerHover();

        raised.ShouldBeFalse();
    }

    [Fact]
    public void UpdatePointerHover_AfterSceneExtentChange_RaisesScenePointerMovedInViewportCoordinates()
    {
        _sut.SetSceneExtent(2200, 1600);
        _cursor.XRespectingGumZoomAndBounds().Returns(120f);
        _cursor.YRespectingGumZoomAndBounds().Returns(90f);
        ScenePointer? pointer = null;
        _sut.ScenePointerMoved += value => pointer = value;

        _sut.UpdatePointerHover();

        _sut.SceneScale.ShouldBe(0.5);
        pointer.ShouldBe(new ScenePointer(120, 90, UiStyles.SceneViewportWidth, UiStyles.SceneViewportHeight));
    }
}
