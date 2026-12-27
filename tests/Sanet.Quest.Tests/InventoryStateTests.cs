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
}
