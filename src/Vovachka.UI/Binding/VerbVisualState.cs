namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual state of one toolbar verb button.</summary>
public sealed record VerbVisualState(string Id, string Text, bool IsSelected, string? CursorKey);
