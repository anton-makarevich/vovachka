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
    internal static readonly ScenePoint LeftEntryPoint = new(100, 698);
    internal static readonly ScenePoint RightEntryPoint = new(1000, 698);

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
        var point = entersFromLeft ? LeftEntryPoint : RightEntryPoint;
        var facing = entersFromLeft ? Facing.Right : Facing.Left;
        context.Apply(new PlaceActor(Actors.Policeman, scene.Id, point, facing));
    }
}
