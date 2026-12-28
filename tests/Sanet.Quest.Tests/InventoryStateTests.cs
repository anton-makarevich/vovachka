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
    public void SetVariable_ItemNotOwned_DoesNotStoreValue()
    {
        var variable = new VariableId("variable.test.amount");
        var otherItem = new ItemId("item.test.other");

        _sut.SetVariable(otherItem, variable, 10);

        _sut.GetVariable(otherItem, variable).ShouldBe(0);
        _sut.GetVariables(otherItem).ShouldBeEmpty();
    }

    [Fact]
    public void AddVariable_ItemNotOwned_DoesNotStoreValue()
    {
        var variable = new VariableId("variable.test.amount");
        var otherItem = new ItemId("item.test.other");

        _sut.AddVariable(otherItem, variable, 10);

        _sut.GetVariable(otherItem, variable).ShouldBe(0);
        _sut.GetVariables(otherItem).ShouldBeEmpty();
    }

    [Fact]
    public void SetVariable_OwnedItem_StoresValue()
    {
        var variable = new VariableId("variable.test.amount");
        _sut.Add(_coin);

        _sut.SetVariable(_coin, variable, 10);

        _sut.GetVariable(_coin, variable).ShouldBe(10);
        _sut.GetVariables(_coin)[variable].ShouldBe(10);
    }

    [Fact]
    public void GetVariables_OwnedItemWithVariables_ReturnsReadOnlyView()
    {
        var variable = new VariableId("variable.test.amount");
        _sut.Add(_coin);
        _sut.SetVariable(_coin, variable, 10);

        var variables = _sut.GetVariables(_coin);

        Should.Throw<NotSupportedException>(() =>
            ((IDictionary<VariableId, int>)variables)[variable] = 20);
        _sut.GetVariable(_coin, variable).ShouldBe(10);
    }

    [Fact]
    public void AddVariable_OwnedItem_AddsToExistingValue()
    {
        var variable = new VariableId("variable.test.amount");
        _sut.Add(_coin);
        _sut.SetVariable(_coin, variable, 10);

        _sut.AddVariable(_coin, variable, 5);

        _sut.GetVariable(_coin, variable).ShouldBe(15);
        _sut.GetVariables(_coin)[variable].ShouldBe(15);
    }

    [Fact]
    public void SetVariable_ZeroValue_RemovesVariable()
    {
        var variable = new VariableId("variable.test.amount");
        _sut.Add(_coin);
        _sut.SetVariable(_coin, variable, 10);

        _sut.SetVariable(_coin, variable, 0);

        _sut.GetVariable(_coin, variable).ShouldBe(0);
        _sut.GetVariables(_coin).ShouldBeEmpty();
    }

    [Fact]
    public void Remove_PartialCount_KeepsItemVariables()
    {
        var variable = new VariableId("variable.test.amount");
        _sut.Add(_coin, 2);
        _sut.SetVariable(_coin, variable, 10);

        _sut.Remove(_coin);

        _sut.GetVariable(_coin, variable).ShouldBe(10);
    }

    [Fact]
    public void Remove_LastCount_ClearsItemVariables()
    {
        var variable = new VariableId("variable.test.amount");
        _sut.Add(_coin, 2);
        _sut.SetVariable(_coin, variable, 10);
        _sut.Remove(_coin);

        _sut.Remove(_coin);

        _sut.GetVariable(_coin, variable).ShouldBe(0);
    }

    [Fact]
    public void Clear_WithItemVariables_ClearsItemVariables()
    {
        var variable = new VariableId("variable.test.amount");
        _sut.Add(_coin);
        _sut.SetVariable(_coin, variable, 20);

        _sut.Clear();

        _sut.GetVariable(_coin, variable).ShouldBe(0);
    }

    [Fact]
    public void Clone_WithItemVariables_CopiesValuesIndependently()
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
