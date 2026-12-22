namespace Sanet.Vovachka.Presentation;

/// <summary>Requests that the host shake the screen.</summary>
/// <param name="DurationSeconds">Shake duration in seconds.</param>
public sealed record ShakeScreenHostCue(double DurationSeconds) : HostCue;
