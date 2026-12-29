namespace Sanet.Vovachka.Presentation;

/// <summary>Requests application shutdown through a host/platform abstraction.</summary>
public interface IApplicationExitService
{
    /// <summary>Requests the host application to exit.</summary>
    void RequestExit();
}
