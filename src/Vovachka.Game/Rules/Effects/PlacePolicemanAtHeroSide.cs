using Sanet.Quest.Core;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules.Effects;

/// <summary>
/// Places the pursuing policeman at the left or right scene edge matching the side where the hero
/// entered the current scene. Inside scenes always use the entrance side because their current
/// spawn is the door.
/// </summary>
internal sealed record PlacePolicemanAtHeroSide : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        var state = context.State;
        if (!state.Actors.TryGetValue(state.Hero, out var hero) ||
            !state.Actors.ContainsKey(Actors.Policeman))
        {
            return;
        }

        var scene = context.Definition.FindScene(state.CurrentScene);
        if (scene is null)
        {
            return;
        }

        var spawn = context.Definition.FindSpawn(scene.Id, state.CurrentSpawn);
        var entryX = spawn?.Position.X ?? hero.Position.X;
        var entersFromLeft = entryX < (scene.Extent.Width / 2d);
        var defaultPosition = context.Definition.FindActor(Actors.Policeman)?.DefaultPosition
            ?? hero.Position;
        var point = entersFromLeft
            ? defaultPosition
            : new ScenePoint(scene.Extent.Width - defaultPosition.X, defaultPosition.Y);
        var facing = entersFromLeft ? Facing.Right : Facing.Left;
        context.Apply(new PlaceActor(Actors.Policeman, scene.Id, point, facing));
    }
}
