using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation;

/// <summary>Notifies the host that the active session chapter changed or the session was replaced.</summary>
/// <param name="Chapter">Chapter currently active after the transition.</param>
public sealed record ChapterChangedHostCue(ChapterId Chapter) : HostCue;
