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
            Stackable: true);
        var sut = new InventoryItemViewModel(definition, 3, true, TestGameFactory.CreateLocalization());

        sut.IdValue.ShouldBe("item.test");
        sut.NameKey.ShouldBe(new TextKey("text.test.item.name"));
        sut.DescriptionKey.ShouldBe(new TextKey("text.test.item.description"));
        sut.IconKey.ShouldBe("icon.test");
        sut.Count.ShouldBe(3);
        sut.Name.ShouldBe("loc:text.test.item.name");
        sut.Description.ShouldBe("loc:text.test.item.description");
        sut.IsActiveTool.ShouldBeTrue();
    }

    [Fact]
    public void Constructor_WithDescriptionArguments_FormatsDescription()
    {
        var variable = new VariableId("variable.test.money");
        var definition = new ItemDefinition(
            new ItemId("item.test"),
            new TextKey("text.test.item.name"),
            new TextKey("text.test.item.description"),
            DescriptionArguments: [new VariableReference(variable)]);
        var localization = TestGameFactory.CreateLocalization(new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.item.name"] = "Wallet",
            ["text.test.item.description"] = "Contains {0} rubles"
        });

        var sut = new InventoryItemViewModel(
            definition,
            1,
            false,
            localization,
            [150]);

        sut.Description.ShouldBe("Contains 150 rubles");
    }

    [Fact]
    public void Constructor_WithMalformedDescriptionTemplate_ReturnsRawTemplate()
    {
        var variable = new VariableId("variable.test.money");
        var definition = new ItemDefinition(
            new ItemId("item.test"),
            new TextKey("text.test.item.name"),
            new TextKey("text.test.item.description"),
            DescriptionArguments: [new VariableReference(variable)]);
        var localization = TestGameFactory.CreateLocalization(new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.item.name"] = "Wallet",
            ["text.test.item.description"] = "Contains {0"
        });

        var sut = new InventoryItemViewModel(
            definition,
            1,
            false,
            localization,
            [150]);

        sut.Description.ShouldBe("Contains {0");
    }
}
