using Sanet.Vovachka.Game.Persistence;
using Sanet.Vovachka.Game.Tests.Fixtures;

namespace Sanet.Vovachka.Game.Tests;

public class VovachkaQuestTests
{
    private readonly VovachkaQuest _sut = new(new InMemorySaveStore(), Act1TestDriver.FixedNow);

    [Fact]
    public void HasInventory_WhenBagNotAcquired_ReturnsFalse()
    {
        _sut.HasInventory.ShouldBeFalse();
    }

    [Fact]
    public void HasInventory_WhenBagAcquired_ReturnsTrue()
    {
        Act1TestDriver.DismissIntro(_sut.Session);
        Act1TestDriver.AcquireBagAndCloseWardrobe(_sut.Session);

        _sut.HasInventory.ShouldBeTrue();
    }
}
