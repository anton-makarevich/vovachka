namespace Sanet.Vovachka.Monogame;

internal sealed class HostSettings
{
    public string WindowTitle { get; init; } = "Vovachka";

    public int WindowWidth { get; init; } = 1024;

    public int WindowHeight { get; init; } = 768;

    public float MusicVolume { get; init; } = 0.7f;

    public float SfxVolume { get; init; } = 0.8f;

    public bool IsMuted { get; init; }

    public float GameplaySpeedMultiplier { get; init; } = 1f;
}
