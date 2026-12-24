using System.Collections.ObjectModel;
using Gum.Forms;
using Gum.Forms.Controls;
using Gum.Wireframe;
using NSubstitute;
using RenderingLibrary;
using RenderingLibrary.Graphics;

namespace Sanet.Vovachka.UI.Tests.Fixtures;

internal static class GumUiTestEnvironment
{
    internal const string CollectionName = "GumUi";

    private static readonly object Sync = new();
    private static readonly Dictionary<IRenderableIpso, int> AppliedAlphas = [];
    private static bool _initialized;

    internal static void EnsureInitialized()
    {
        if (_initialized)
        {
            return;
        }

        lock (Sync)
        {
            if (_initialized)
            {
                return;
            }

            var gumService = Substitute.For<IGumService>();
            gumService.IsInitialized.Returns(true);
            gumService.Renderer.Returns(Substitute.For<IRenderer>());
            IGumService.Default = gumService;
            GraphicalUiElement.SetPropertyOnRenderable = ApplyProperty;

            var templates = FrameworkElement.DefaultFormsTemplates;
            templates.TryAdd(typeof(Label), new VisualTemplate((Func<GraphicalUiElement>)CreateTextControlVisual));
            templates.TryAdd(typeof(Button), new VisualTemplate((Func<GraphicalUiElement>)CreateTextControlVisual));
            templates.TryAdd(typeof(ToggleButton), new VisualTemplate((Func<GraphicalUiElement>)CreateTextControlVisual));
            templates.TryAdd(typeof(ScrollViewer), new VisualTemplate((Func<GraphicalUiElement>)CreateScrollViewerVisual));
            _initialized = true;
        }
    }

    internal static int? GetAppliedAlpha(Label label)
    {
        if (label.TextComponent?.RenderableComponent is not IRenderableIpso renderable)
        {
            return null;
        }

        lock (Sync)
        {
            return AppliedAlphas.TryGetValue(renderable, out var alpha) ? alpha : null;
        }
    }

    private static bool ApplyProperty(
        IRenderableIpso renderable,
        GraphicalUiElement element,
        string propertyName,
        object? value)
    {
        if (propertyName == "Text" && renderable is IText text && value is string rawText)
        {
            text.RawText = rawText;
            return true;
        }

        if (propertyName == "Alpha" && value is int alpha)
        {
            lock (Sync)
            {
                AppliedAlphas[renderable] = alpha;
            }

            return true;
        }

        return false;
    }

    private static GraphicalUiElement CreateTextControlVisual()
    {
        var visual = CreateContainerVisual();
        var text = Substitute.For<IFormsText>();
        var rawText = string.Empty;
        text.When(candidate => candidate.RawText = Arg.Any<string>())
            .Do(call => rawText = call.Arg<string>());
        ((IText)text).RawText.Returns(_ => rawText);
        ((IRenderableIpso)text).Children.Returns(new ObservableCollection<IRenderableIpso>());
        var textElement = new GraphicalUiElement(text, visual) { Name = "TextInstance" };
        visual.AddChild(textElement);
        return visual;
    }

    private static GraphicalUiElement CreateScrollViewerVisual()
    {
        var visual = CreateContainerVisual();
        var innerPanel = new InteractiveGue(new InvisibleRenderable()) { Name = "InnerPanelInstance" };
        var clipContainer = new InteractiveGue(new InvisibleRenderable()) { Name = "ClipContainerInstance" };
        var stickyHeaderOverlay = new InteractiveGue(new InvisibleRenderable()) { Name = "StickyHeaderOverlayInstance" };
        visual.AddChild(clipContainer);
        clipContainer.AddChild(innerPanel);
        visual.AddChild(stickyHeaderOverlay);
        return visual;
    }

    private static GraphicalUiElement CreateContainerVisual() =>
        new InteractiveGue(new InvisibleRenderable());
}
