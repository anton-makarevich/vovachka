using System.Runtime.CompilerServices;
using Gum.Forms;
using Gum.Forms.Controls;
using Gum.Wireframe;
using NSubstitute;
using RenderingLibrary;
using RenderingLibrary.Graphics;

namespace Sanet.Vovachka.UI.Tests.Fixtures;

/// <summary>
/// Minimal headless Gum Forms visual templates used to exercise overlay components without a MonoGame host.
/// </summary>
internal static class HeadlessGumForms
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        var service = Substitute.For<IGumService>();
        service.IsInitialized.Returns(true);
        service.Root.Returns(new InteractiveGue());
        service.CanvasWidth.Returns(1280);
        service.CanvasHeight.Returns(720);
        service.Renderer.Returns(Substitute.For<IRenderer>());
        IGumService.Default = service;
        ISystemManagers.Default = Substitute.For<ISystemManagers>();
        GraphicalUiElement.SetPropertyOnRenderable = (ipso, _, propertyName, value) =>
        {
            if (propertyName == "Text" && ipso is IText text)
            {
                text.RawText = value?.ToString();
                return true;
            }

            return false;
        };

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
        root.AddChild(CreateGue(new HeadlessTextRenderable(), "TextInstance"));
        root.AddExposedVariable("Text", "TextInstance.Text");
        return root;
    });

    private static VisualTemplate CreatePlainTemplate() => new((_, _) => CreateGue());

    private static InteractiveGue CreateGue(IRenderable? renderable = null, string? name = null)
    {
        var gue = new InteractiveGue(renderable ?? new InvisibleRenderable());
        if (name is not null)
        {
            gue.Name = name;
        }

        gue.AddToManagers(ISystemManagers.Default, null);
        return gue;
    }

    private sealed class HeadlessTextRenderable : InvisibleRenderable, IText
    {
        public string? RawText { get; set; }

        public string? StoredMarkupText { get; set; }

        public float DescenderHeight => 0f;

        public float FontScale => 1f;

        public float WrappedTextWidth => 0f;

        public float WrappedTextHeight => 0f;

        float? IText.Width { get => null; set { } }

        public TextOverflowVerticalMode TextOverflowVerticalMode { get; set; }

        public void SetNeedsRefreshToTrue()
        {
        }

        public void UpdatePreRenderDimensions()
        {
        }
    }
}
