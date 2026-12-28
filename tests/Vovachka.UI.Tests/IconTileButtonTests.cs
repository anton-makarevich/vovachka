using Gum.Forms.Controls;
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
}
