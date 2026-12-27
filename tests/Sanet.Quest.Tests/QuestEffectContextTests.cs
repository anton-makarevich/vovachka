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
