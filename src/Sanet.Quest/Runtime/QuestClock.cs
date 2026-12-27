namespace Sanet.Quest.Runtime;

/// <summary>Deterministic session clock advanced by <see cref="QuestSession.Update"/>.</summary>
public sealed class QuestClock
{
    /// <summary>Creates a clock at the supplied UTC time, or the Unix epoch by default.</summary>
    public QuestClock(DateTimeOffset? utcNow = null)
    {
        UtcNow = utcNow ?? DateTimeOffset.UnixEpoch;
    }

    /// <summary>Current UTC time.</summary>
    public DateTimeOffset UtcNow { get; private set; }

    /// <summary>Advances the clock by a non-negative delta.</summary>
    public void Advance(TimeSpan delta)
    {
        if (delta < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(delta), "Delta cannot be negative.");
        }

        UtcNow += delta;
    }

    internal void SetUtcNow(DateTimeOffset value) => UtcNow = value;
}
