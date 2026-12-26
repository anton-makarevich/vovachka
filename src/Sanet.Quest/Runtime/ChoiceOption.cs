using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>A choice option presented to the player.</summary>
public sealed record ChoiceOption(string Id, TextKey Text);
