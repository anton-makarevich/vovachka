using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds localized scene labels for the Act III village signs.</summary>
internal static class Act3SceneLabels
{
    internal static readonly SceneLabelDefinition VillageGrandfather = new(
        Texts.VillageLabelGrandfather,
        new ScenePoint(-3, 336),
        120,
        34);

    internal static readonly SceneLabelDefinition VillageBekish = new(
        Texts.VillageLabelBekish,
        new ScenePoint(1017.3, 336),
        82,
        34);

    internal static readonly SceneLabelDefinition VillageVaroni = new(
        Texts.VillageLabelVaroni,
        new ScenePoint(448, 328),
        210,
        66);

    internal static readonly SceneLabelDefinition BekishYardBekish = new(
        Texts.VillageLabelBekish,
        new ScenePoint(16, 341.3),
        82,
        34);

    internal static IReadOnlyList<SceneLabelDefinition> CreateVillage() =>
    [
        VillageGrandfather,
        VillageBekish,
        VillageVaroni
    ];

    internal static IReadOnlyList<SceneLabelDefinition> CreateBekishYard() =>
    [
        BekishYardBekish
    ];
}
