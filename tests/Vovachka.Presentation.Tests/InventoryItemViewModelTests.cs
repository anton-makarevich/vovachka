using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class InventoryItemViewModelTests
{
    [Fact]
    public void Constructor_ProjectsItemDefinitionLocalizedTextAndState()
    {
        var definition = new ItemDefinition(
            new ItemId("item.test"),
            new TextKey("text.test.item.name"),
            new TextKey("text.test.item.description"),
            "icon.test",
            Stackable: true,
            LookText: new TextKey("text.test.item.look"),
            UseText: new TextKey("text.test.item.use"));

        var sut = new InventoryItemViewModel(definition, 3, true, TestGameFactory.CreateLocalization());

        sut.IdValue.ShouldBe("item.test");
        sut.NameKey.ShouldBe(new TextKey("text.test.item.name"));
        sut.DescriptionKey.ShouldBe(new TextKey("text.test.item.description"));
        sut.LookKey.ShouldBe(new TextKey("text.test.item.look"));
        sut.UseKey.ShouldBe(new TextKey("text.test.item.use"));
        sut.IconKey.ShouldBe("icon.test");
        sut.Stackable.ShouldBeTrue();
        sut.Count.ShouldBe(3);
        sut.Name.ShouldBe("loc:text.test.item.name");
        sut.Description.ShouldBe("loc:text.test.item.description");
        sut.LookText.ShouldBe("loc:text.test.item.look");
        sut.UseText.ShouldBe("loc:text.test.item.use");
        sut.IsActiveTool.ShouldBeTrue();
    }
}
