using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds BusStop scene hotspots.</summary>
internal static class BusStopHotspots
{
    internal static IReadOnlyList<HotspotDefinition> Create() =>
    [
            new HotspotDefinition(
                Hotspots.BusStopSidewalk,
                Scenes.BusStop,
                SceneGeometry.Rect(48, 544, 1010, 226),
                new ScenePoint(550, 650),
                40,
                Priority: -10),
            SceneGeometry.NewHotspot(Hotspots.BusStopExitStreet, Scenes.BusStop, 1056, 512, 44, 258, 1067, 667),
            SceneGeometry.NewHotspot(Hotspots.BusStopTicketWindow, Scenes.BusStop, 528, 304, 98, 98, 573, 547),
            SceneGeometry.NewHotspot(Hotspots.BusStopSign, Scenes.BusStop, 272, 112, 530, 66, 550, 620),
            SceneGeometry.NewHotspot(Hotspots.BusStopSchedule, Scenes.BusStop, 288, 192, 146, 210, 350, 620),
            SceneGeometry.NewHotspot(Hotspots.BusStopInformation, Scenes.BusStop, 640, 192, 130, 210, 700, 620),
            SceneGeometry.NewHotspot(Hotspots.BusStopSuburbanLabel, Scenes.BusStop, 448, 192, 162, 34, 520, 620),
            SceneGeometry.NewHotspot(Hotspots.BusStopTicketLabel, Scenes.BusStop, 448, 224, 162, 66, 520, 620),
            SceneGeometry.NewHotspot(Hotspots.BusStopFenceInscription, Scenes.BusStop, 976, 256, 124, 258, 1000, 620),
            SceneGeometry.NewHotspot(Hotspots.BusStopFenceLeft, Scenes.BusStop, 0, 224, 114, 354, 50, 620),
            SceneGeometry.NewHotspot(Hotspots.BusStopFencePanel, Scenes.BusStop, 784, 256, 194, 258, 850, 620),
            SceneGeometry.NewHotspot(Hotspots.BusStopFenceSection, Scenes.BusStop, 112, 256, 162, 258, 180, 620)
        ];
}
