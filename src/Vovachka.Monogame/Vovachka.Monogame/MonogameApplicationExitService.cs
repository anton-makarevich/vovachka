using Sanet.Vovachka.Presentation;

namespace Sanet.Vovachka.Monogame;

internal sealed class MonogameApplicationExitService : IApplicationExitService
{
    private readonly Microsoft.Xna.Framework.Game _game;

    internal MonogameApplicationExitService(Microsoft.Xna.Framework.Game game)
    {
        ArgumentNullException.ThrowIfNull(game);
        _game = game;
    }

    public void RequestExit() => _game.Exit();
}
