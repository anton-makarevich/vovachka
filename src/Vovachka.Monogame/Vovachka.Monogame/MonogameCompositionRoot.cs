using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework.Graphics;
using RenderingLibrary.Content;
using Sanet.Localization;
using Sanet.MVVM.Core.Services;
using Sanet.MVVM.Navigation.Gum;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Persistence;
using Sanet.Vovachka.Localization;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI.Screens;

namespace Sanet.Vovachka.Monogame;

internal static class MonogameCompositionRoot
{
    public static ServiceProvider Build(
        GraphicsDevice graphicsDevice,
        string contentRoot,
        IContentLoader? fallbackContentLoader,
        IApplicationExitService applicationExit,
        IGumNavigationHost gumNavigationHost)
    {
        ArgumentNullException.ThrowIfNull(graphicsDevice);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRoot);
        ArgumentNullException.ThrowIfNull(applicationExit);
        ArgumentNullException.ThrowIfNull(gumNavigationHost);
        var services = new ServiceCollection();
        services.AddLocalization(new VovachkaLocalizationResourcesProvider(
            typeof(LocalizationResourcesAnchor).Assembly,
            LocalizationResourcesAnchor.ResourceBaseName));
        services.AddSingleton<HostSettings>();
        services.AddSingleton(applicationExit);
        services.AddSingleton<ISaveStore>(_ => OperatingSystem.IsBrowser()
            ? new BrowserSaveStore()
            : new DesktopSaveStore());
        services.AddSingleton<QuestDefinition>(_ => VovachkaWorld.CreateValidated());
        services.AddSingleton<VovachkaQuest>(provider => new VovachkaQuest(
            provider.GetRequiredService<QuestDefinition>(),
            provider.GetRequiredService<ISaveStore>()));
        services.AddSingleton<GameAssetProvider>(_ =>
            new GameAssetProvider(graphicsDevice, contentRoot, fallbackContentLoader));
        services.AddSingleton<HostAudioService>();
        services.AddSingleton(_ => VovachkaWorld.CreateAssetIndex());
        services.AddSingleton<HostAssetScopeController>();
        services.AddSingleton<HostCueHandler>();
        services.AddSingleton<IGumNavigationHost>(gumNavigationHost);
        services.AddSingleton<GumNavigationService>(provider =>
            new GumNavigationService(provider, provider.GetRequiredService<IGumNavigationHost>()));
        services.AddSingleton<INavigationService>(provider =>
            provider.GetRequiredService<GumNavigationService>());
        services.AddSingleton<IMainMenuViewModelChildFactory>(
            DefaultMainMenuViewModelChildFactory.Instance);
        services.AddTransient<MainMenuViewModel>();
        services.AddTransient<GameViewModel>();
        var provider = services.BuildServiceProvider();
        RegisterViews(provider.GetRequiredService<GumNavigationService>());
        return provider;
    }

    private static void RegisterViews(GumNavigationService navigation)
    {
        navigation.RegisterViews(typeof(MainMenuScreen), typeof(MainMenuViewModel));
        navigation.RegisterViews(typeof(GameScreen), typeof(GameViewModel));
    }
}
