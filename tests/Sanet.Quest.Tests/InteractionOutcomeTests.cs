using Sanet.Quest.Core;
using Sanet.Quest.Runtime;

namespace Sanet.Quest.Tests;

public class InteractionOutcomeTests
{
    [Fact]
    public void Rejected_WithStatusAndReason_ReturnsRejectedOutcomeWithoutEvents()
    {
        var outcome = InteractionOutcome.Rejected(QuestStatus.Ended, true, "input locked");

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("input locked");
        outcome.Status.ShouldBe(QuestStatus.Ended);
        outcome.InputLocked.ShouldBeTrue();
        outcome.PendingSequence.ShouldBeNull();
        outcome.Events.ShouldBeEmpty();
    }
}
