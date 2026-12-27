using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class TransformItemTests
{
    [Fact]
    public void Apply_WhenSourceItemMissing_LeavesInventoryUnchanged()
    {
        var session = ToyWorld.CreateSessionWithEffects(
            [new TransformItem(ToyWorld.RawSausage, ToyWorld.CookedSausage, FromCount: 2, ToCount: 1)]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        session.State.Inventory.Count(ToyWorld.RawSausage).ShouldBe(0);
        session.State.Inventory.Count(ToyWorld.CookedSausage).ShouldBe(0);
    }
}
