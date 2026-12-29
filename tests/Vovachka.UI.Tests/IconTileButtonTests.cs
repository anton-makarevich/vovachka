using Gum.Forms;
using Gum.Forms.Controls;
using Gum.Wireframe;
using RenderingLibrary;
using RenderingLibrary.Graphics;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumGlobalStateCollection.Name)]
public class IconTileButtonTests
{
    [Fact]
    public void Constructor_AddsNonInteractiveIconAndLabelChildrenToToggleButton()
    {
        var sut = new IconTileButton(UiStyles.SideRailTileWidth, UiStyles.SideRailTileHeight);

        var children = HeadlessGumForms.Descendants(sut);
        var icon = children.OfType<Image>().ShouldHaveSingleItem();
        var label = children.OfType<Label>().ShouldHaveSingleItem();

        sut.ShouldBeAssignableTo<ToggleButton>();
        sut.Width.ShouldBe(UiStyles.SideRailTileWidth);
        sut.Height.ShouldBe(UiStyles.SideRailTileHeight);
        icon.Visual.HasEvents.ShouldBeFalse();
        label.Visual.HasEvents.ShouldBeFalse();
    }

    [Fact]
    public void Constructor_WithoutIcon_CentersLabelVertically()
    {
        var sut = new IconTileButton(UiStyles.SideRailTileWidth, UiStyles.SideRailTileHeight);

        var label = HeadlessGumForms.Descendants(sut).OfType<Label>().ShouldHaveSingleItem();

        label.Y.ShouldBe((UiStyles.SideRailTileHeight - UiStyles.TileLabelHeight) / 2);
    }

    [Fact]
    public void SetContent_WithIcon_PlacesLabelUnderTileIcon()
    {
        var sut = new IconTileButton(UiStyles.InventoryTileWidth, UiStyles.InventoryTileHeight);

        sut.SetContent("letter-icon", "Letter");

        var children = HeadlessGumForms.Descendants(sut);
        var icon = children.OfType<Image>().ShouldHaveSingleItem();
        var label = children.OfType<Label>().ShouldHaveSingleItem();
        sut.IconKey.ShouldBe("letter-icon");
        icon.Width.ShouldBe(UiStyles.TileIconSize);
        icon.Height.ShouldBe(UiStyles.TileIconSize);
        label.Text.ShouldBe("Letter");
        label.Y.ShouldBeGreaterThanOrEqualTo(icon.Y + icon.Height);
        sut.Text.ShouldBe("Letter");
    }

    [Fact]
    public void SetContent_WithoutIcon_CentersLabelVertically()
    {
        var sut = new IconTileButton(UiStyles.SideRailTileWidth, UiStyles.SideRailTileHeight);

        sut.SetContent(null, "Menu");

        var children = HeadlessGumForms.Descendants(sut);
        var icon = children.OfType<Image>().ShouldHaveSingleItem();
        var label = children.OfType<Label>().ShouldHaveSingleItem();
        sut.IconKey.ShouldBeNull();
        label.Text.ShouldBe("Menu");
        label.Y.ShouldBe((UiStyles.SideRailTileHeight - UiStyles.TileLabelHeight) / 2);
        sut.Text.ShouldBe("Menu");
    }

    [Fact]
    public void Click_RaisesHandledClickAndTogglesCheckedState()
    {
        var sut = new IconTileButton(UiStyles.SideRailTileWidth, UiStyles.SideRailTileHeight);
        var clickCount = 0;
        sut.Click += (_, _) => clickCount++;

        sut.PerformClick(null);

        clickCount.ShouldBe(1);
        sut.IsChecked.ShouldBe(true);
    }

    [Fact]
    public void Constructor_WhenLabelTemplateHasNoTextComponent_ConstructsTileWithoutApplyingTextStyle()
    {
        // Arrange
        var templates = FrameworkElement.DefaultFormsTemplates;
        var originalTemplate = templates[typeof(Label)];
        templates[typeof(Label)] = new VisualTemplate((_, _) => HeadlessGumForms.CreateGue());

        try
        {
            // Act
            var sut = new IconTileButton(UiStyles.SideRailTileWidth, UiStyles.SideRailTileHeight);

            // Assert
            var children = HeadlessGumForms.Descendants(sut);
            var label = children.OfType<Label>().ShouldHaveSingleItem();
            children.OfType<Image>().ShouldHaveSingleItem();
            label.TextComponent.ShouldBeNull();
            label.Visual.HasEvents.ShouldBeFalse();
            sut.IconKey.ShouldBeNull();
        }
        finally
        {
            templates[typeof(Label)] = originalTemplate;
        }
    }

    [Fact]
    public void Constructor_WhenLabelTextComponentSupportsStyle_AppliesSmallFontAndCenterAlignment()
    {
        // Arrange
        var templates = FrameworkElement.DefaultFormsTemplates;
        var originalTemplate = templates[typeof(Label)];
        templates[typeof(Label)] = new VisualTemplate((_, _) =>
        {
            var root = HeadlessGumForms.CreateGue();
            var textElement = new HeadlessTextStyleElement(
                HeadlessGumForms.CreateTextRenderable(),
                "TextInstance");
            root.AddChild(textElement);
            root.AddExposedVariable("Text", "TextInstance.Text");
            return root;
        });

        try
        {
            // Act
            var sut = new IconTileButton(UiStyles.SideRailTileWidth, UiStyles.SideRailTileHeight);
            sut.SetContent("menu-icon", "Menu");

            // Assert
            var label = HeadlessGumForms.Descendants(sut).OfType<Label>().ShouldHaveSingleItem();
            var textComponent = label.TextComponent.ShouldNotBeNull();
            label.Text.ShouldBe("Menu");
            sut.Text.ShouldBe("Menu");
            textComponent.TryGetProperty("FontSize", out var fontSize).ShouldBeTrue();
            fontSize.ShouldBe((int)UiStyles.SmallFontSize);
            textComponent.TryGetProperty("HorizontalAlignment", out var alignment).ShouldBeTrue();
            alignment.ShouldBe(HorizontalAlignment.Center);
            textComponent.TryGetProperty("VerticalAlignment", out var verticalAlignment).ShouldBeTrue();
            verticalAlignment.ShouldBe(VerticalAlignment.Center);
        }
        finally
        {
            templates[typeof(Label)] = originalTemplate;
        }
    }

    private sealed class HeadlessTextStyleElement : GraphicalUiElement
    {
        public HeadlessTextStyleElement(IRenderable renderable, string name)
            : base(renderable, null)
        {
            Name = name;
            AddToManagers(ISystemManagers.Default, null);
            FontSize = (int)UiStyles.DefaultFontSize;
            HorizontalAlignment = HorizontalAlignment.Left;
            VerticalAlignment = VerticalAlignment.Top;
        }

        public int FontSize { get; set; }

        public HorizontalAlignment HorizontalAlignment { get; set; }

        public VerticalAlignment VerticalAlignment { get; set; }
    }
}
