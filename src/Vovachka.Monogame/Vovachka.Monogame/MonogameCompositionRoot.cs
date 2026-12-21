using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework.Graphics;
using RenderingLibrary.Content;
using Sanet.Localization;
using Sanet.Localization.Providers;
using Sanet.MVVM.Core.Services;
using Sanet.Quest;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Persistence;
using Sanet.Vovachka.Localization;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Monogame;

internal static class MonogameCompositionRoot
{
    public static ServiceProvider Build(
        GraphicsDevice graphicsDevice,
        string contentRoot,
        IContentLoader? fallbackContentLoader)
    {
        ArgumentNullException.ThrowIfNull(graphicsDevice);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRoot);
        var services = new ServiceCollection();
        services.AddLocalization(new EmbeddedResourcesProvider(
            typeof(LocalizationResourcesAnchor).Assembly,
            LocalizationResourcesAnchor.ResourceBaseName));
        services.AddSingleton<HostSettings>();
        services.AddSingleton<ISaveStore>(_ => new DesktopSaveStore());
        services.AddSingleton<QuestDefinition>(_ => VovachkaWorld.CreateValidated());
        services.AddSingleton<VovachkaQuest>(provider => new VovachkaQuest(
            provider.GetRequiredService<QuestDefinition>(),
            provider.GetRequiredService<ISaveStore>()));
        services.AddSingleton<GameAssetProvider>(_ =>
            new GameAssetProvider(graphicsDevice, contentRoot, fallbackContentLoader));
        services.AddSingleton<HostAudioService>();
        services.AddSingleton<HostCueHandler>();
        services.AddSingleton<GumNavigationService>();
        services.AddSingleton<INavigationService>(provider =>
            provider.GetRequiredService<GumNavigationService>());
        services.AddTransient<GameViewModel>();
        return services.BuildServiceProvider();
    }
}
