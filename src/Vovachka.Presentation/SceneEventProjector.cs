using Sanet.Quest.Runtime;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal static class SceneEventProjector
{
    internal static void Process(IGameSessionHost host, SceneViewModel scene, QuestEvent questEvent)
    {
        var hero = host.Quest.Session.State.Hero;
        switch (questEvent)
        {
            case SceneChangedEvent:
                scene.RefreshFromSession();
                break;
            case MoveActorEvent move when move.Actor == hero:
                scene.RefreshHeroFromSession();
                break;
            case PlaceActorEvent place when place.Actor == hero:
                scene.RefreshFromSession();
                break;
            case SetActorVisibleEvent visible when visible.Actor == hero:
                scene.RefreshHeroFromSession();
                break;
            case ActorArrivedEvent arrived when arrived.Actor == hero:
                scene.RefreshHeroFromSession();
                break;
        }
    }
}
