using System.Windows.Input;
using AsyncAwaitBestPractices.MVVM;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal static class GameCommandFactory
{
    internal static ICommand CreateNewGameCommand(GameViewModel game)
    {
        ArgumentNullException.ThrowIfNull(game);
        return new RelayCommand(game.NewGame);
    }

    internal static ICommand CreateContinueCommand(GameViewModel game)
    {
        ArgumentNullException.ThrowIfNull(game);
        return new AsyncCommand(
            () => ContinueAsync(game),
            _ => true,
            _ => game.SetStatus(PresentationTexts.LoadFailed));
    }

    private static async Task ContinueAsync(GameViewModel game)
    {
        game.IsBusy = true;
        try
        {
            var error = await LatestSaveLoader.LoadAsync(game.Quest);
            if (error is not null)
            {
                game.SetStatus(error);
                return;
            }

            game.OnSessionReplaced();
        }
        finally
        {
            game.RefreshFromSession();
        }
    }
}
