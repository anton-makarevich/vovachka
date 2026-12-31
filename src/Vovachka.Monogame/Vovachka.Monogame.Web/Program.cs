using System.Runtime.Versioning;
using MonoGame.Runtime.Browser.WebGL2;

namespace Sanet.Vovachka.Monogame.Web;

/// <summary>Browser composition root; all application wiring lives in the shared renderer.</summary>
[SupportedOSPlatform("browser")]
internal static class Program
{
    private static async Task Main()
    {
        await BrowserGame.RunAsync(new VovachkaMonogameGame());
    }
}
