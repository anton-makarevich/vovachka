using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds localized scene labels for the shop and pharmacy interiors.</summary>
internal static class Act2SceneLabels
{
    internal static IReadOnlyList<SceneLabelDefinition> CreateShopInterior() =>
    [
        new(Texts.ShopInteriorBreadLabel, new ScenePoint(304, 80), 178, 34),
        new(Texts.ShopInteriorDrinksLabel, new ScenePoint(656, 80), 178, 34),
        new(Texts.ShopInteriorSausageLabel, new ScenePoint(656, 496), 178, 34)
    ];

    internal static IReadOnlyList<SceneLabelDefinition> CreatePharmacyInterior() =>
    [
        new(Texts.PharmacyInteriorVitaminsLabel, new ScenePoint(288, 80), 162, 34),
        new(Texts.PharmacyInteriorMedicineLabel, new ScenePoint(640, 80), 162, 34)
    ];
}
