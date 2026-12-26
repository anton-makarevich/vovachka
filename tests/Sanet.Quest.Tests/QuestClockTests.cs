using Sanet.Quest.Runtime;

namespace Sanet.Quest.Tests;

public class QuestClockTests
{
    [Fact]
    public void Advance_NegativeDelta_ThrowsArgumentOutOfRangeException()
    {
        var start = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var sut = new QuestClock(start);

        var exception = Should.Throw<ArgumentOutOfRangeException>(() => sut.Advance(TimeSpan.FromSeconds(-1)));

        exception.ParamName.ShouldBe("delta");
        sut.UtcNow.ShouldBe(start);
    }
}
