namespace Sanet.Vovachka.Presentation.Tests.Fixtures;

internal sealed class ManualTimeProvider : TimeProvider
{
    internal ManualTimeProvider(DateTimeOffset utcNow)
    {
        UtcNow = utcNow;
    }

    internal DateTimeOffset UtcNow { get; private set; }

    internal void Advance(TimeSpan delta) => UtcNow += delta;

    public override DateTimeOffset GetUtcNow() => UtcNow;
}
