using Gum.Forms.Controls;
using Gum.Wireframe;
using GumRuntime;
using RenderingLibrary.Graphics;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumGlobalStateCollection.Name)]
public class EventFeedEntryPanelTests : IDisposable
{
    public EventFeedEntryPanelTests()
    {
        HeadlessGumForms.RegisterRectangleElement();
    }

    [Fact]
    public void Constructor_AddsNormalBackgroundBehindChildControls()
    {
        var panel = new EventFeedEntryPanel();
        var child = new Panel();
        panel.AddChild(child);

        var background = panel.Visual.Children[0];
        var fill = background.Children[0].ShouldBeOfType<HeadlessRectangleElement>();

        background.Name.ShouldBe("EventFeedEntryBackground");
        background.Parent.ShouldBeSameAs(panel.Visual);
        panel.Visual.Children.IndexOf(child.Visual).ShouldBe(1);
        fill.FillRed.ShouldBe(EventFeedEntryStyle.Normal.Fill.R);
        fill.FillGreen.ShouldBe(EventFeedEntryStyle.Normal.Fill.G);
        fill.FillBlue.ShouldBe(EventFeedEntryStyle.Normal.Fill.B);
        fill.FillAlpha.ShouldBe(EventFeedEntryStyle.Normal.Fill.A);
        fill.StrokeRed.ShouldBe(EventFeedEntryStyle.Normal.Border.R);
        fill.StrokeGreen.ShouldBe(EventFeedEntryStyle.Normal.Border.G);
        fill.StrokeBlue.ShouldBe(EventFeedEntryStyle.Normal.Border.B);
        fill.StrokeAlpha.ShouldBe(EventFeedEntryStyle.Normal.Border.A);
        fill.StrokeWidth.ShouldBe(EventFeedEntryStyle.Normal.BorderThickness);
    }

    [Fact]
    public void IsNewest_WhenEnabled_AppliesNewestHighlight()
    {
        var panel = new EventFeedEntryPanel();

        panel.IsNewest = true;

        var fill = panel.Visual.Children[0].Children[0].ShouldBeOfType<HeadlessRectangleElement>();
        fill.FillRed.ShouldBe(EventFeedEntryStyle.Newest.Fill.R);
        fill.FillGreen.ShouldBe(EventFeedEntryStyle.Newest.Fill.G);
        fill.FillBlue.ShouldBe(EventFeedEntryStyle.Newest.Fill.B);
        fill.StrokeRed.ShouldBe(EventFeedEntryStyle.Newest.Border.R);
        fill.StrokeGreen.ShouldBe(EventFeedEntryStyle.Newest.Border.G);
        fill.StrokeBlue.ShouldBe(EventFeedEntryStyle.Newest.Border.B);
        fill.StrokeWidth.ShouldBe(EventFeedEntryStyle.Newest.BorderThickness);
    }

    [Fact]
    public void Opacity_WhenFading_ScalesFillAndStrokeAlpha()
    {
        var panel = new EventFeedEntryPanel
        {
            IsNewest = true,
            Opacity = 0.5f
        };

        var fill = panel.Visual.Children[0].Children[0].ShouldBeOfType<HeadlessRectangleElement>();
        fill.FillAlpha.ShouldBe((int)MathF.Round(EventFeedEntryStyle.Newest.Fill.A * 0.5f));
        fill.StrokeAlpha.ShouldBe((int)MathF.Round(EventFeedEntryStyle.Newest.Border.A * 0.5f));
    }

    [Fact]
    public void Constructor_WithoutRectangleRenderable_ThrowsInvalidOperationException()
    {
        ElementSaveExtensions.RegisterGueInstantiation(
            "Rectangle",
            () => new GraphicalUiElement(),
            overwriteIfAlreadyExists: true);

        var exception = Should.Throw<InvalidOperationException>(() => new EventFeedEntryPanel());

        exception.Message.ShouldContain("EventFeedEntryBackground requires a runtime Rectangle renderable.");
        exception.Message.ShouldContain("GumService");
    }

    [Fact]
    public void Constructor_WhenRectangleDoesNotSupportRequiredVariable_ThrowsInvalidOperationException()
    {
        ElementSaveExtensions.RegisterGueInstantiation(
            "Rectangle",
            () => new GraphicalUiElement(new InvisibleRenderable(), null),
            overwriteIfAlreadyExists: true);

        var exception = Should.Throw<InvalidOperationException>(() => new EventFeedEntryPanel());

        exception.Message.ShouldContain("Rectangle");
        exception.Message.ShouldContain("IsFilled");
    }

    [Fact]
    public void Constructor_WhenRectangleIgnoresRequiredVariable_ThrowsInvalidOperationException()
    {
        ElementSaveExtensions.RegisterGueInstantiation(
            "Rectangle",
            () => new IgnoredStrokeWidthRectangle(),
            overwriteIfAlreadyExists: true);

        var exception = Should.Throw<InvalidOperationException>(() => new EventFeedEntryPanel());

        exception.Message.ShouldContain("Rectangle");
        exception.Message.ShouldContain("StrokeWidth");
        exception.Message.ShouldContain("did not apply");
    }

    public void Dispose()
    {
        HeadlessGumForms.RegisterRectangleElement();
    }

    private sealed class IgnoredStrokeWidthRectangle : HeadlessRectangleElement
    {
        public override float StrokeWidth { get => 0f; set { } }
    }
}
