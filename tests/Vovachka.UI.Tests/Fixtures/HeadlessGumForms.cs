using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Gum.Forms;
using Gum.Forms.Controls;
using Gum.Wireframe;
using GumRuntime;
using RenderingLibrary;
using RenderingLibrary.Graphics;

namespace Sanet.Vovachka.UI.Tests.Fixtures;

/// <summary>
/// Minimal headless Gum Forms visual templates used to exercise overlay components without a MonoGame host.
/// </summary>
internal static class HeadlessGumForms
{
    private static readonly ConcurrentDictionary<IRenderableIpso, int> AppliedAlphas = new();
    private static readonly ConcurrentDictionary<IRenderableIpso, string?> AppliedSources = new();
    private static readonly ConcurrentDictionary<(IRenderableIpso Renderable, string Channel), int> AppliedTextChannels = new();

    [ModuleInitializer]
    internal static void Initialize()
    {
        var service = Substitute.For<IGumService>();
        service.IsInitialized.Returns(true);
        service.Root.Returns(new InteractiveGue());
        service.CanvasWidth.Returns(1280);
        service.CanvasHeight.Returns(720);
        service.Renderer.Returns(Substitute.For<IRenderer>());
        service.CreateSpriteRenderable().Returns(_ => new InvisibleRenderable());
        IGumService.Default = service;
        ISystemManagers.Default = Substitute.For<ISystemManagers>();
        GraphicalUiElement.SetPropertyOnRenderable = (ipso, _, propertyName, value) =>
        {
            if (propertyName == "Text" && ipso is IText text)
            {
                text.RawText = value?.ToString();
                return true;
            }

            if (propertyName == "Alpha" && value is int alpha)
            {
                AppliedAlphas[ipso] = alpha;
                return true;
            }

            if (propertyName == "SourceFile" && value is string source)
            {
                AppliedSources[ipso] = source;
                return true;
            }

            if (propertyName is "Red" or "Green" or "Blue" && value is int channel)
            {
                AppliedTextChannels[(ipso, propertyName)] = channel;
                return true;
            }

            return false;
        };

        RegisterRectangleElement();

        var templates = FrameworkElement.DefaultFormsTemplates;
        templates[typeof(Label)] = CreateTextTemplate();
        templates[typeof(Button)] = CreateTextTemplate();
        templates[typeof(ToggleButton)] = CreateTextTemplate();
        templates[typeof(Image)] = CreatePlainTemplate();
        templates[typeof(StackPanel)] = CreatePlainTemplate();
        templates[typeof(ScrollViewer)] = new VisualTemplate((_, _) =>
        {
            var root = CreateGue();
            root.AddChild(CreateGue(name: "InnerPanelInstance"));
            return root;
        });
    }

    internal static int? GetAppliedAlpha(Label label) =>
        label.TextComponent?.RenderableComponent is IRenderableIpso renderable &&
        AppliedAlphas.TryGetValue(renderable, out var alpha)
            ? alpha
            : null;

    internal static string? GetAppliedSource(Image image) =>
        image.Visual.RenderableComponent is IRenderableIpso renderable &&
        AppliedSources.TryGetValue(renderable, out var source)
            ? source
            : null;

    internal static (int Red, int Green, int Blue)? GetAppliedTextColor(Label label)
    {
        if (label.TextComponent?.RenderableComponent is not IRenderableIpso renderable ||
            !AppliedTextChannels.TryGetValue((renderable, "Red"), out var red) ||
            !AppliedTextChannels.TryGetValue((renderable, "Green"), out var green) ||
            !AppliedTextChannels.TryGetValue((renderable, "Blue"), out var blue))
        {
            return null;
        }

        return (red, green, blue);
    }

    internal static void RegisterRectangleElement() =>
        ElementSaveExtensions.RegisterGueInstantiation(
            "Rectangle",
            () => new HeadlessRectangleElement(),
            overwriteIfAlreadyExists: true);

    internal static IReadOnlyList<FrameworkElement> Descendants(FrameworkElement root)
    {
        var elements = new List<FrameworkElement>();
        Collect(root.Visual, elements);
        return elements;
    }

    internal static Button FindButton(FrameworkElement root, string text) =>
        Descendants(root).OfType<Button>().Single(button => button.Text == text);

    internal static ToggleButton FindToggleButton(FrameworkElement root, string text) =>
        Descendants(root).OfType<ToggleButton>().Single(button => button.Text == text);

    internal static Label FindLabel(FrameworkElement root, string text) =>
        Descendants(root).OfType<Label>().Single(label => label.Text == text);

    private static void Collect(GraphicalUiElement node, List<FrameworkElement> elements)
    {
        foreach (var child in node.Children)
        {
            if ((child as InteractiveGue)?.FormsControlAsObject is FrameworkElement element)
            {
                elements.Add(element);
            }

            Collect(child, elements);
        }
    }

    private static VisualTemplate CreateTextTemplate() => new((_, _) =>
    {
        var root = CreateGue();
        root.AddChild(CreateGue(CreateTextRenderable(), "TextInstance"));
        root.AddExposedVariable("Text", "TextInstance.Text");
        return root;
    });

    private static VisualTemplate CreatePlainTemplate() => new((_, _) => CreateGue());

    internal static InvisibleRenderable CreateTextRenderable()
    {
        var renderable = Substitute.For<InvisibleRenderable, IText>();
        var text = (IText)renderable;
        string? rawText = null;
        text.RawText.Returns(_ => rawText);
        text.StoredMarkupText.Returns(_ => rawText);
        text.DescenderHeight.Returns(0f);
        text.FontScale.Returns(1f);
        text.WrappedTextWidth.Returns(0f);
        text.WrappedTextHeight.Returns(0f);
        text.When(t => t.RawText = Arg.Any<string?>())
            .Do(call => rawText = call.Arg<string?>());
        return renderable;
    }

    internal static InteractiveGue CreateGue(IRenderable? renderable = null, string? name = null)
    {
        var gue = new InteractiveGue(renderable ?? new InvisibleRenderable());
        if (name is not null)
        {
            gue.Name = name;
        }

        gue.AddToManagers(ISystemManagers.Default, null);
        return gue;
    }
}
