using Sanet.Quest.Core;
using Sanet.Quest.State;

namespace Sanet.Quest.Tests;

public class InventoryStateTests
{
    private readonly InventoryState _sut = new();
    private readonly ItemId _coin = new("item.test.coin");

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Add_NonPositiveCount_ThrowsArgumentOutOfRangeException(int count)
    {
        var exception = Should.Throw<ArgumentOutOfRangeException>(() => _sut.Add(_coin, count));

        exception.ParamName.ShouldBe("count");
        _sut.Contains(_coin).ShouldBeFalse();
    }

    [Fact]
    public void SetCount_NegativeCount_ThrowsArgumentOutOfRangeException()
    {
        var exception = Should.Throw<ArgumentOutOfRangeException>(() => _sut.SetCount(_coin, -1));

        exception.ParamName.ShouldBe("count");
        _sut.Contains(_coin).ShouldBeFalse();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Remove_NonPositiveCount_ThrowsArgumentOutOfRangeException(int count)
    {
        _sut.Add(_coin, 2);

        var exception = Should.Throw<ArgumentOutOfRangeException>(() => _sut.Remove(_coin, count));

        exception.ParamName.ShouldBe("count");
        _sut.Count(_coin).ShouldBe(2);
    }

    [Fact]
    public void ItemVariables_SetAddGetAndIgnoreUnownedItem()
    {
        var variable = new VariableId("variable.test.amount");
        var otherItem = new ItemId("item.test.other");

        _sut.SetVariable(otherItem, variable, 10);
        _sut.GetVariable(otherItem, variable).ShouldBe(0);
        _sut.GetVariables(otherItem).ShouldBeEmpty();

        _sut.Add(_coin);
        _sut.SetVariable(_coin, variable, 10);
        _sut.AddVariable(_coin, variable, 5);

        _sut.GetVariable(_coin, variable).ShouldBe(15);
        _sut.GetVariables(_coin)[variable].ShouldBe(15);
        _sut.SetVariable(_coin, variable, 0);
        _sut.GetVariable(_coin, variable).ShouldBe(0);
        _sut.GetVariables(_coin).ShouldBeEmpty();
    }

    [Fact]
    public void ItemVariables_ClearWithRemovedLastCountAndInventoryClear()
    {
        var variable = new VariableId("variable.test.amount");
        _sut.Add(_coin, 2);
        _sut.SetVariable(_coin, variable, 10);

        _sut.Remove(_coin);
        _sut.GetVariable(_coin, variable).ShouldBe(10);

        _sut.Remove(_coin);
        _sut.GetVariable(_coin, variable).ShouldBe(0);

        _sut.Add(_coin);
        _sut.SetVariable(_coin, variable, 20);
        _sut.Clear();
        _sut.GetVariable(_coin, variable).ShouldBe(0);
    }

    [Fact]
    public void Clone_CopiesItemVariablesIndependently()
    {
        var variable = new VariableId("variable.test.amount");
        _sut.Add(_coin);
        _sut.SetVariable(_coin, variable, 10);

        var clone = _sut.Clone();
        clone.SetVariable(_coin, variable, 25);

        clone.GetVariable(_coin, variable).ShouldBe(25);
        _sut.GetVariable(_coin, variable).ShouldBe(10);
    }
}
