using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Emits a message event.</summary>
public sealed record ShowMessageStep(TextKey Text, TextKey? Speaker = null) : SequenceStep;
