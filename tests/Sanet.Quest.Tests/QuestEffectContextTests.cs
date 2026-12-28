using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class QuestEffectContextTests
{
    [Fact]
    public void CustomEffect_CanReadEventsAndEmitAdditionalEvents()
    {
        var custom = new RecordingEffect(ToyWorld.TextSeqHello);
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new ShowMessage(ToyWorld.TextWorldDefault),
            custom
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        custom.ObservedEventCount.ShouldBe(1);
        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe(
        [
            ToyWorld.TextWorldDefault,
            ToyWorld.TextSeqHello
        ]);
    }

    [Fact]
    public void ShowMessageEffect_WithArguments_ResolvesStoryAndItemValuesIntoEvent()
    {
        var itemVariable = new VariableId("variable.toy.item.charge");
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new AddVariable(ToyWorld.Money, 7),
            new GiveItem(ToyWorld.Coin),
            new SetItemVariable(ToyWorld.Coin, itemVariable, 42),
            new ShowMessage(
                ToyWorld.TextWorldDefault,
                Arguments:
                [
                    new VariableReference(ToyWorld.Money),
                    new VariableReference(itemVariable, ToyWorld.Coin)
                ])
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        var message = outcome.Events.OfType<ShowMessageEvent>().ShouldHaveSingleItem();
        message.Text.ShouldBe(ToyWorld.TextWorldDefault);
        message.Arguments.ShouldBe([7, 42]);
        session.State.Inventory.GetVariable(ToyWorld.Coin, itemVariable).ShouldBe(42);
    }

    private sealed class RecordingEffect : IQuestEffect
    {
        private readonly TextKey _message;

        public RecordingEffect(TextKey message)
        {
            _message = message;
        }

        public int ObservedEventCount { get; private set; }

        public void Apply(QuestEffectContext context)
        {
            ObservedEventCount = context.Events.Count;
            context.Emit(new ShowMessageEvent(_message));
        }
    }
}
