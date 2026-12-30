using Sanet.Quest.Runtime;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal static class SceneEventProjector
{
    internal static void Process(VovachkaQuest quest, SceneViewModel scene, QuestEvent questEvent)
    {
        var hero = quest.Session.State.Hero;
        switch (questEvent)
        {
            case SceneChangedEvent:
                scene.RefreshFromSession();
                break;
            case MoveActorEvent move when move.Actor == hero:
                scene.RefreshHeroFromSession();
                break;
            case MoveActorEvent:
                scene.RefreshActorsFromSession();
                break;
            case PlaceActorEvent place when place.Actor == hero:
                scene.RefreshFromSession();
                break;
            case PlaceActorEvent:
                scene.RefreshActorsFromSession();
                break;
            case SetActorVisibleEvent visible when visible.Actor == hero:
                scene.RefreshHeroFromSession();
                break;
            case SetActorVisibleEvent:
                scene.RefreshActorsFromSession();
                break;
            case ActorArrivedEvent arrived when arrived.Actor == hero:
                scene.RefreshHeroFromSession();
                break;
            case ActorArrivedEvent:
                scene.RefreshActorsFromSession();
                break;
            case SceneSpriteMovedEvent:
                scene.RefreshSpritesFromSession();
                break;
        }
    }
}
