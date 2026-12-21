using Sanet.Vovachka.Monogame;

namespace Sanet.Vovachka.Monogame.Desktop;

/// <summary>Desktop composition root; all application wiring lives in the shared renderer.</summary>
internal static class Program
{
    private static void Main()
    {
        using var game = new VovachkaMonogameGame();
        game.Run();
    }
}
