namespace Sanet.Vovachka.Presentation;

internal sealed class NullApplicationExitService : IApplicationExitService
{
    internal static NullApplicationExitService Instance { get; } = new();

    private NullApplicationExitService()
    {
    }

    public void RequestExit()
    {
    }
}
