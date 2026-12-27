using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Requests the host to start playing music.</summary>
public sealed record PlayMusicEvent(AudioCueId Cue) : QuestEvent;
