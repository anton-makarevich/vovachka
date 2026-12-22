using System.Windows.Input;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal static class GameCommandFactory
{
    internal static ICommand CreateNewGameCommand(GameViewModel game)
    {
        ArgumentNullException.ThrowIfNull(game);
        return new RelayCommand(game.NewGame);
    }
}
