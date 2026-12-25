namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual state of one transient side-rail event feed entry.</summary>
public sealed record MessageVisualState(
    long Id,
    string Text,
    string? Speaker,
    bool IsNewest,
    float VerticalOffset,
    float Opacity,
    double AgeSeconds);
