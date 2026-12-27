using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation.Tests;

public class ItemCombinationTests
{
    [Fact]
    public void Constructor_StoresToolAndTarget()
    {
        var tool = new ItemId("item.test.tool");
        var target = new ItemId("item.test.target");

        var combination = new ItemCombination(tool, target);

        combination.Tool.ShouldBe(tool);
        combination.Target.ShouldBe(target);
    }
}
