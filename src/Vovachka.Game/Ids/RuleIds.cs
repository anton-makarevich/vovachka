using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable rule identifiers used by game content.</summary>
public static class RuleIds
{
    /// <summary>World-level fallback rule.</summary>
    public static readonly RuleId WorldDefault = new("world.default");

    /// <summary>Hallway wardrobe look rule.</summary>
    public static readonly RuleId HallWardrobeLook = new("hall.wardrobe.look");

    /// <summary>Hallway wardrobe open rule.</summary>
    public static readonly RuleId HallWardrobeOpen = new("hall.wardrobe.open");

    /// <summary>Hallway wardrobe already-open fallback.</summary>
    public static readonly RuleId HallWardrobeAlreadyOpen = new("hall.wardrobe.already-open");

    /// <summary>Hallway wardrobe door look rule.</summary>
    public static readonly RuleId HallWardrobeDoorLook = new("hall.wardrobe.door.look");

    /// <summary>Hallway wardrobe close rule.</summary>
    public static readonly RuleId HallWardrobeClose = new("hall.wardrobe.close");

    /// <summary>Hallway wardrobe door already-closed fallback.</summary>
    public static readonly RuleId HallWardrobeDoorAlreadyClosed = new("hall.wardrobe.door.already-closed");

    /// <summary>Hallway wardrobe interior look rule.</summary>
    public static readonly RuleId HallWardrobeInteriorLook = new("hall.wardrobe.interior.look");

    /// <summary>Hallway bag pickup rule.</summary>
    public static readonly RuleId HallBagTake = new("hall.bag.take");

    /// <summary>Hallway bag already-taken fallback.</summary>
    public static readonly RuleId HallBagAlreadyTaken = new("hall.bag.already-taken");

    /// <summary>Hallway letter look rule.</summary>
    public static readonly RuleId HallLetterLook = new("hall.letter.look");

    /// <summary>Hallway letter pickup rule.</summary>
    public static readonly RuleId HallLetterTake = new("hall.letter.take");

    /// <summary>Hallway letter open-wardrobe fallback.</summary>
    public static readonly RuleId HallLetterCloseWardrobe = new("hall.letter.close-wardrobe");

    /// <summary>Hallway letter missing-bag fallback.</summary>
    public static readonly RuleId HallLetterNeedBag = new("hall.letter.need-bag");

    /// <summary>Hallway exit to bedroom look rule.</summary>
    public static readonly RuleId HallExitBedroomLook = new("hall.exit.bedroom.look");

    /// <summary>Hallway exit to bedroom walk rule.</summary>
    public static readonly RuleId HallExitBedroomWalk = new("hall.exit.bedroom.walk");

    /// <summary>Hallway exit to bedroom use rule.</summary>
    public static readonly RuleId HallExitBedroomUse = new("hall.exit.bedroom.use");

    /// <summary>Hallway exit to bedroom open-wardrobe use fallback.</summary>
    public static readonly RuleId HallExitBedroomUseBlocked = new("hall.exit.bedroom.use-blocked");

    /// <summary>Hallway exit to living-room look rule.</summary>
    public static readonly RuleId HallExitLivingLook = new("hall.exit.living.look");

    /// <summary>Hallway exit to living-room walk rule.</summary>
    public static readonly RuleId HallExitLivingWalk = new("hall.exit.living.walk");

    /// <summary>Hallway exit to living-room use rule.</summary>
    public static readonly RuleId HallExitLivingUse = new("hall.exit.living.use");

    /// <summary>Hallway exit to living-room open-wardrobe walk fallback.</summary>
    public static readonly RuleId HallExitLivingWalkBlocked = new("hall.exit.living.walk-blocked");

    /// <summary>Hallway exit to corridor look rule.</summary>
    public static readonly RuleId HallExitCorridorLook = new("hall.exit.corridor.look");

    /// <summary>Hallway exit to corridor walk rule.</summary>
    public static readonly RuleId HallExitCorridorWalk = new("hall.exit.corridor.walk");

    /// <summary>Hallway exit to corridor use rule.</summary>
    public static readonly RuleId HallExitCorridorUse = new("hall.exit.corridor.use");

    /// <summary>Hallway exit to corridor open-wardrobe walk fallback.</summary>
    public static readonly RuleId HallExitCorridorWalkBlocked = new("hall.exit.corridor.walk-blocked");

    /// <summary>Hallway street-door look rule.</summary>
    public static readonly RuleId HallExitStreetLook = new("hall.exit.street.look");

    /// <summary>Hallway street-door hand-use fallback.</summary>
    public static readonly RuleId HallExitStreetUseLocked = new("hall.exit.street.use-locked");

    /// <summary>Hallway street-door walk fallback.</summary>
    public static readonly RuleId HallExitStreetWalkLocked = new("hall.exit.street.walk-locked");

    /// <summary>Hallway street-door key-with-closed-wardrobe rule.</summary>
    public static readonly RuleId HallExitStreetKey = new("hall.exit.street");

    /// <summary>Hallway street-door key-with-open-wardrobe fallback.</summary>
    public static readonly RuleId HallExitStreetKeyBlocked = new("hall.exit.street.key-blocked");

    /// <summary>Bedroom hammer look rule.</summary>
    public static readonly RuleId BedroomHammerLook = new("bedroom.hammer.look");

    /// <summary>Bedroom hammer pickup rule.</summary>
    public static readonly RuleId BedroomHammerTake = new("bedroom.hammer.take");

    /// <summary>Bedroom hammer missing-bag fallback.</summary>
    public static readonly RuleId BedroomHammerNeedBag = new("bedroom.hammer.need-bag");

    /// <summary>Bedroom pencil look rule.</summary>
    public static readonly RuleId BedroomPencilLook = new("bedroom.pencil.look");

    /// <summary>Bedroom pencil pickup rule.</summary>
    public static readonly RuleId BedroomPencilTake = new("bedroom.pencil.take");

    /// <summary>Bedroom pencil missing-bag fallback.</summary>
    public static readonly RuleId BedroomPencilNeedBag = new("bedroom.pencil.need-bag");

    /// <summary>Bedroom lamp look rule.</summary>
    public static readonly RuleId BedroomLampLook = new("bedroom.lamp.look");

    /// <summary>Bedroom lamp turn-on rule.</summary>
    public static readonly RuleId BedroomLampOn = new("bedroom.lamp.on");

    /// <summary>Bedroom lamp turn-off rule.</summary>
    public static readonly RuleId BedroomLampOff = new("bedroom.lamp.off");

    /// <summary>Bedroom exit to hallway look rule.</summary>
    public static readonly RuleId BedroomExitHallLook = new("bedroom.exit.hall.look");

    /// <summary>Bedroom exit to hallway use rule.</summary>
    public static readonly RuleId BedroomExitHallUse = new("bedroom.exit.hall.use");

    /// <summary>Bedroom exit to hallway walk rule.</summary>
    public static readonly RuleId BedroomExitHallWalk = new("bedroom.exit.hall.walk");

    /// <summary>Living-room door look rule.</summary>
    public static readonly RuleId LivingDoorLook = new("living.door.look");

    /// <summary>Living-room door open rule.</summary>
    public static readonly RuleId LivingDoorOpen = new("living.door.open");

    /// <summary>Living-room door already-open fallback.</summary>
    public static readonly RuleId LivingDoorAlreadyOpen = new("living.door.already-open");

    /// <summary>Open living-room door look rule.</summary>
    public static readonly RuleId LivingDoorCloseLook = new("living.door.close.look");

    /// <summary>Living-room door close rule.</summary>
    public static readonly RuleId LivingDoorClose = new("living.door.close");

    /// <summary>Living-room door already-closed fallback.</summary>
    public static readonly RuleId LivingDoorAlreadyClosed = new("living.door.already-closed");

    /// <summary>Living-room key look rule.</summary>
    public static readonly RuleId LivingKeyLook = new("living.key.look");

    /// <summary>Living-room key pickup rule.</summary>
    public static readonly RuleId LivingKeyTake = new("living.key.take");

    /// <summary>Living-room key missing-bag fallback.</summary>
    public static readonly RuleId LivingKeyNeedBag = new("living.key.need-bag");

    /// <summary>Living-room wallet look rule.</summary>
    public static readonly RuleId LivingWalletLook = new("living.wallet.look");

    /// <summary>Living-room wallet pickup rule.</summary>
    public static readonly RuleId LivingWalletTake = new("living.wallet.take");

    /// <summary>Living-room wallet missing-bag fallback.</summary>
    public static readonly RuleId LivingWalletNeedBag = new("living.wallet.need-bag");

    /// <summary>Living-room exit to hallway look rule.</summary>
    public static readonly RuleId LivingExitHallLook = new("living.exit.hall.look");

    /// <summary>Living-room exit to hallway use rule.</summary>
    public static readonly RuleId LivingExitHallUse = new("living.exit.hall.use");

    /// <summary>Living-room exit to hallway walk rule.</summary>
    public static readonly RuleId LivingExitHallWalk = new("living.exit.hall.walk");

    /// <summary>Corridor toilet look rule.</summary>
    public static readonly RuleId CorridorToiletLook = new("corridor.toilet.look");

    /// <summary>Corridor toilet use rule.</summary>
    public static readonly RuleId CorridorToiletUse = new("corridor.toilet.use");

    /// <summary>Corridor toilet already-used fallback.</summary>
    public static readonly RuleId CorridorToiletAlreadyDone = new("corridor.toilet.already-done");

    /// <summary>Corridor bath look rule.</summary>
    public static readonly RuleId CorridorBathLook = new("corridor.bath.look");

    /// <summary>Corridor bath use fallback.</summary>
    public static readonly RuleId CorridorBathUse = new("corridor.bath.use");

    /// <summary>Corridor kitchen look rule.</summary>
    public static readonly RuleId CorridorKitchenLook = new("corridor.kitchen.look");

    /// <summary>Corridor kitchen use fallback.</summary>
    public static readonly RuleId CorridorKitchenUse = new("corridor.kitchen.use");

    /// <summary>Corridor exit to hallway look rule.</summary>
    public static readonly RuleId CorridorExitHallLook = new("corridor.exit.hall.look");

    /// <summary>Corridor exit to hallway use rule.</summary>
    public static readonly RuleId CorridorExitHallUse = new("corridor.exit.hall.use");

    /// <summary>Corridor exit to hallway walk rule.</summary>
    public static readonly RuleId CorridorExitHallWalk = new("corridor.exit.hall.walk");

    /// <summary>Inventory letter look/read rule.</summary>
    public static readonly RuleId InventoryLetterLook = new("inventory.letter.look");

    /// <summary>Inventory letter use/read rule.</summary>
    public static readonly RuleId InventoryLetterUse = new("inventory.letter.use");

    /// <summary>Key-used-on-letter joke rule.</summary>
    public static readonly RuleId InventoryLetterKeyJoke = new("inventory.letter.key-joke");

    /// <summary>Inventory hammer look rule.</summary>
    public static readonly RuleId InventoryHammerLook = new("inventory.hammer.look");

    /// <summary>Inventory hammer use fallback.</summary>
    public static readonly RuleId InventoryHammerUse = new("inventory.hammer.use");

    /// <summary>Inventory key look rule.</summary>
    public static readonly RuleId InventoryKeyLook = new("inventory.key.look");

    /// <summary>Inventory key use fallback.</summary>
    public static readonly RuleId InventoryKeyUse = new("inventory.key.use");

    /// <summary>Inventory wallet look rule.</summary>
    public static readonly RuleId InventoryWalletLook = new("inventory.wallet.look");

    /// <summary>Inventory wallet use fallback.</summary>
    public static readonly RuleId InventoryWalletUse = new("inventory.wallet.use");

    /// <summary>Sleeping-pills-on-sausage crafting rule.</summary>
    public static readonly RuleId InventorySausageSleepingPills = new("inventory.sausage.sleeping-pills");

    /// <summary>Sleeping-pills-on-doctors-sausage crafting rule.</summary>
    public static readonly RuleId InventorySausageDoctorsSleepingPills = new("inventory.sausage-doctors.sleeping-pills");

    /// <summary>Hero look rule.</summary>
    public static readonly RuleId SelfLook = new("self.look");

    /// <summary>Hero hand-use rule.</summary>
    public static readonly RuleId SelfUse = new("self.use");

    /// <summary>First self-hammer hit rule.</summary>
    public static readonly RuleId SelfHammerHit1 = new("self.hammer.hit1");

    /// <summary>Second self-hammer hit rule.</summary>
    public static readonly RuleId SelfHammerHit2 = new("self.hammer.hit2");

    /// <summary>Third self-hammer hit rule.</summary>
    public static readonly RuleId SelfHammerHit3 = new("self.hammer.hit3");

    /// <summary>First self-stick hit rule.</summary>
    public static readonly RuleId SelfStickHit1 = new("self.stick.hit1");

    /// <summary>Second self-stick hit rule.</summary>
    public static readonly RuleId SelfStickHit2 = new("self.stick.hit2");

    /// <summary>Third self-stick hit rule.</summary>
    public static readonly RuleId SelfStickHit3 = new("self.stick.hit3");

    /// <summary>Key-used-on-self joke rule.</summary>
    public static readonly RuleId SelfKeyJoke = new("self.key-joke");

    /// <summary>Hammer-on-hallway-wardrobe rule.</summary>
    public static readonly RuleId HallWardrobeHammer = new("hall.wardrobe.hammer");

    /// <summary>Hallway wardrobe right panel look rule.</summary>
    public static readonly RuleId HallWardrobePanelLook = new("hall.wardrobe.panel.look");

    /// <summary>Hallway wardrobe right panel use rule.</summary>
    public static readonly RuleId HallWardrobePanelUse = new("hall.wardrobe.panel.use");

    /// <summary>Hammer-on-wardrobe-panel rule.</summary>
    public static readonly RuleId HallWardrobePanelHammer = new("hall.wardrobe.panel.hammer");

    /// <summary>Hallway open-wardrobe hanger look rule.</summary>
    public static readonly RuleId HallWardrobeHangerLook = new("hall.wardrobe.hanger.look");

    /// <summary>Hallway open-wardrobe hanger use rule.</summary>
    public static readonly RuleId HallWardrobeHangerUse = new("hall.wardrobe.hanger.use");

    /// <summary>Hallway open-wardrobe mirror look rule.</summary>
    public static readonly RuleId HallWardrobeMirrorLook = new("hall.wardrobe.mirror.look");

    /// <summary>Hallway open-wardrobe mirror use rule.</summary>
    public static readonly RuleId HallWardrobeMirrorUse = new("hall.wardrobe.mirror.use");

    /// <summary>First hallway mirror hammer hit rule.</summary>
    public static readonly RuleId HallWardrobeMirrorHammerHit1 = new("hall.wardrobe.mirror.hammer.hit1");

    /// <summary>Second hallway mirror hammer hit rule.</summary>
    public static readonly RuleId HallWardrobeMirrorHammerHit2 = new("hall.wardrobe.mirror.hammer.hit2");

    /// <summary>Third hallway mirror hammer hit rule.</summary>
    public static readonly RuleId HallWardrobeMirrorHammerHit3 = new("hall.wardrobe.mirror.hammer.hit3");

    /// <summary>Key-on-hallway-mirror joke rule.</summary>
    public static readonly RuleId HallWardrobeMirrorKeyJoke = new("hall.wardrobe.mirror.key-joke");

    /// <summary>Hallway shelf look rule.</summary>
    public static readonly RuleId HallShelfLook = new("hall.shelf.look");

    /// <summary>Hallway shelf use rule.</summary>
    public static readonly RuleId HallShelfUse = new("hall.shelf.use");

    /// <summary>Hallway floor look rule.</summary>
    public static readonly RuleId HallFloorLook = new("hall.floor.look");

    /// <summary>Hallway floor use rule.</summary>
    public static readonly RuleId HallFloorUse = new("hall.floor.use");

    /// <summary>Key-on-bedroom-door joke rule.</summary>
    public static readonly RuleId HallExitBedroomKey = new("hall.exit.bedroom.key");

    /// <summary>Hammer-on-street-door joke rule.</summary>
    public static readonly RuleId HallExitStreetHammer = new("hall.exit.street.hammer");

    /// <summary>Bedroom lamp hand-use no-op rule.</summary>
    public static readonly RuleId BedroomLampUse = new("bedroom.lamp.use");

    /// <summary>Hammer-on-bedroom-lamp rule.</summary>
    public static readonly RuleId BedroomLampHammer = new("bedroom.lamp.hammer");

    /// <summary>Bedroom lamp switch look no-op rule.</summary>
    public static readonly RuleId BedroomLampSwitchLook = new("bedroom.lamp-switch.look");

    /// <summary>Bedroom lamp switch turn-on rule.</summary>
    public static readonly RuleId BedroomLampSwitchUse = new("bedroom.lamp-switch.use");

    /// <summary>Bedroom lamp switch already-on fallback.</summary>
    public static readonly RuleId BedroomLampSwitchAlreadyOn = new("bedroom.lamp-switch.already-on");

    /// <summary>Bedroom wardrobe look rule.</summary>
    public static readonly RuleId BedroomWardrobeLook = new("bedroom.wardrobe.look");

    /// <summary>Bedroom wardrobe use rule.</summary>
    public static readonly RuleId BedroomWardrobeUse = new("bedroom.wardrobe.use");

    /// <summary>Hammer-on-bedroom-wardrobe rule.</summary>
    public static readonly RuleId BedroomWardrobeHammer = new("bedroom.wardrobe.hammer");

    /// <summary>Bedroom table look rule.</summary>
    public static readonly RuleId BedroomTableLook = new("bedroom.table.look");

    /// <summary>Bedroom table use rule.</summary>
    public static readonly RuleId BedroomTableUse = new("bedroom.table.use");

    /// <summary>Hammer-on-bedroom-table rule.</summary>
    public static readonly RuleId BedroomTableHammer = new("bedroom.table.hammer");

    /// <summary>Bedroom book look rule.</summary>
    public static readonly RuleId BedroomBookLook = new("bedroom.book.look");

    /// <summary>Bedroom book use rule.</summary>
    public static readonly RuleId BedroomBookUse = new("bedroom.book.use");

    /// <summary>Pencil drawing in the bedroom book rule.</summary>
    public static readonly RuleId BedroomBookDraw = new("bedroom.book.draw");

    /// <summary>Repeated pencil drawing in the bedroom book fallback.</summary>
    public static readonly RuleId BedroomBookDrawAlready = new("bedroom.book.draw-already");

    /// <summary>Bedroom floor look rule.</summary>
    public static readonly RuleId BedroomFloorLook = new("bedroom.floor.look");

    /// <summary>Bedroom floor use rule.</summary>
    public static readonly RuleId BedroomFloorUse = new("bedroom.floor.use");

    /// <summary>Living-room portrait look rule.</summary>
    public static readonly RuleId LivingPortraitLook = new("living.portrait.look");

    /// <summary>Living-room portrait use rule.</summary>
    public static readonly RuleId LivingPortraitUse = new("living.portrait.use");

    /// <summary>Hammer-on-living-room-portrait rule.</summary>
    public static readonly RuleId LivingPortraitHammer = new("living.portrait.hammer");

    /// <summary>Living-room clock look rule.</summary>
    public static readonly RuleId LivingClockLook = new("living.clock.look");

    /// <summary>Living-room clock hand-use no-op rule.</summary>
    public static readonly RuleId LivingClockUse = new("living.clock.use");

    /// <summary>Living-room TV look rule.</summary>
    public static readonly RuleId LivingTvLook = new("living.tv.look");

    /// <summary>Living-room TV use rule.</summary>
    public static readonly RuleId LivingTvUse = new("living.tv.use");

    /// <summary>Hammer-on-living-room-TV rule.</summary>
    public static readonly RuleId LivingTvHammer = new("living.tv.hammer");

    /// <summary>Living-room foreground table look rule.</summary>
    public static readonly RuleId LivingTableLook = new("living.table.look");

    /// <summary>Living-room foreground table use rule.</summary>
    public static readonly RuleId LivingTableUse = new("living.table.use");

    /// <summary>Living-room table-book look rule.</summary>
    public static readonly RuleId LivingTableBookLook = new("living.table-book.look");

    /// <summary>Living-room table-book use rule.</summary>
    public static readonly RuleId LivingTableBookUse = new("living.table-book.use");

    /// <summary>Living-room floor look rule.</summary>
    public static readonly RuleId LivingFloorLook = new("living.floor.look");

    /// <summary>Living-room floor use rule.</summary>
    public static readonly RuleId LivingFloorUse = new("living.floor.use");

    /// <summary>Living-room left foreground floor look rule.</summary>
    public static readonly RuleId LivingForegroundLeftLook = new("living.foreground.left.look");

    /// <summary>Living-room left foreground floor use rule.</summary>
    public static readonly RuleId LivingForegroundLeftUse = new("living.foreground.left.use");

    /// <summary>Living-room left foreground floor walk joke rule.</summary>
    public static readonly RuleId LivingForegroundLeftWalk = new("living.foreground.left.walk");

    /// <summary>Living-room right foreground floor look rule.</summary>
    public static readonly RuleId LivingForegroundRightLook = new("living.foreground.right.look");

    /// <summary>Living-room right foreground floor use rule.</summary>
    public static readonly RuleId LivingForegroundRightUse = new("living.foreground.right.use");

    /// <summary>Living-room right foreground floor walk joke rule.</summary>
    public static readonly RuleId LivingForegroundRightWalk = new("living.foreground.right.walk");

    /// <summary>Living-room door mirror look rule.</summary>
    public static readonly RuleId LivingDoorMirrorLook = new("living.door.mirror.look");

    /// <summary>Living-room door mirror use rule.</summary>
    public static readonly RuleId LivingDoorMirrorUse = new("living.door.mirror.use");

    /// <summary>First living-room mirror hammer hit rule.</summary>
    public static readonly RuleId LivingDoorMirrorHammerHit1 = new("living.door.mirror.hammer.hit1");

    /// <summary>Second living-room mirror hammer hit rule.</summary>
    public static readonly RuleId LivingDoorMirrorHammerHit2 = new("living.door.mirror.hammer.hit2");

    /// <summary>Third living-room mirror hammer hit rule.</summary>
    public static readonly RuleId LivingDoorMirrorHammerHit3 = new("living.door.mirror.hammer.hit3");

    /// <summary>Key-on-living-room-mirror joke rule.</summary>
    public static readonly RuleId LivingDoorMirrorKeyJoke = new("living.door.mirror.key-joke");

    /// <summary>Key-on-corridor-toilet joke rule.</summary>
    public static readonly RuleId CorridorToiletKeyJoke = new("corridor.toilet.key-joke");

    /// <summary>Open corridor toilet door look rule.</summary>
    public static readonly RuleId CorridorToiletDoorLook = new("corridor.toilet.door.look");

    /// <summary>Open corridor toilet door close rule.</summary>
    public static readonly RuleId CorridorToiletDoorClose = new("corridor.toilet.door.close");

    /// <summary>Corridor toilet seat look no-op rule.</summary>
    public static readonly RuleId CorridorToiletSeatLook = new("corridor.toilet.seat.look");

    /// <summary>Corridor toilet seat use rule.</summary>
    public static readonly RuleId CorridorToiletSeatUse = new("corridor.toilet.seat.use");

    /// <summary>Key-on-corridor-bath joke rule.</summary>
    public static readonly RuleId CorridorBathKeyJoke = new("corridor.bath.key-joke");

    /// <summary>Key-on-corridor-kitchen joke rule.</summary>
    public static readonly RuleId CorridorKitchenKeyJoke = new("corridor.kitchen.key-joke");

    /// <summary>Corridor light-switch look rule.</summary>
    public static readonly RuleId CorridorLightSwitchLook = new("corridor.light-switch.look");

    /// <summary>Corridor light-switch hand-use no-op rule.</summary>
    public static readonly RuleId CorridorLightSwitchUse = new("corridor.light-switch.use");

    /// <summary>Corridor floor look rule.</summary>
    public static readonly RuleId CorridorFloorLook = new("corridor.floor.look");

    /// <summary>Corridor floor use rule.</summary>
    public static readonly RuleId CorridorFloorUse = new("corridor.floor.use");

    /// <summary>Hammer-on-street-left-neighbor-window rule.</summary>
    public static readonly RuleId StreetWindowLeftHammer = new("street.window.left.hammer");

    /// <summary>Hammer-on-street-middle-neighbor-window rule.</summary>
    public static readonly RuleId StreetWindowMiddleHammer = new("street.window.middle.hammer");

    /// <summary>Hammer-on-street-right-neighbor-window rule.</summary>
    public static readonly RuleId StreetWindowRightHammer = new("street.window.right.hammer");

    /// <summary>Hammer-on-shop-exterior-window rule.</summary>
    public static readonly RuleId ShopExteriorWindowHammer = new("shop-exterior.window.hammer");

    /// <summary>Hammer-on-shop-exterior-shop-window rule.</summary>
    public static readonly RuleId ShopExteriorShopWindowHammer = new("shop-exterior.shop-window.hammer");

    /// <summary>Hammer-on-pharmacy-exterior-window rule.</summary>
    public static readonly RuleId PharmacyExteriorWindowHammer = new("pharmacy-exterior.window.hammer");

    /// <summary>Hammer-on-pharmacy-interior-cabinet rule.</summary>
    public static readonly RuleId PharmacyInteriorCabinetHammer = new("pharmacy-interior.cabinet.hammer");

    /// <summary>Sleeping-pills takeover rule in the pharmacy interior.</summary>
    public static readonly RuleId PharmacyInteriorPillsUse = new("pharmacy-interior.pills.use");

    /// <summary>Moonshine-used-on-policeman rule.</summary>
    public static readonly RuleId PolicemanMoonshine = new("policeman.moonshine");

    /// <summary>First pencil drawing on the right bus-stop fence panel rule.</summary>
    public static readonly RuleId BusStopFencePanelPencil = new("bus-stop.fence-panel.pencil");

    /// <summary>Second pencil drawing on the right bus-stop fence panel rule.</summary>
    public static readonly RuleId BusStopFencePanelPencilSecond = new("bus-stop.fence-panel.pencil-second");

    /// <summary>Repeated pencil drawing on the right bus-stop fence panel fallback.</summary>
    public static readonly RuleId BusStopFencePanelPencilAlready = new("bus-stop.fence-panel.pencil-already");

    /// <summary>First pencil drawing on the left bus-stop fence rule.</summary>
    public static readonly RuleId BusStopFenceLeftPencil = new("bus-stop.fence-left.pencil");

    /// <summary>Second pencil drawing on the left bus-stop fence rule.</summary>
    public static readonly RuleId BusStopFenceLeftPencilSecond = new("bus-stop.fence-left.pencil-second");

    /// <summary>Repeated pencil drawing on the left bus-stop fence fallback.</summary>
    public static readonly RuleId BusStopFenceLeftPencilAlready = new("bus-stop.fence-left.pencil-already");

    /// <summary>First pencil drawing on the left bus-stop fence section rule.</summary>
    public static readonly RuleId BusStopFenceSectionPencil = new("bus-stop.fence-section.pencil");

    /// <summary>Second pencil drawing on the left bus-stop fence section rule.</summary>
    public static readonly RuleId BusStopFenceSectionPencilSecond = new("bus-stop.fence-section.pencil-second");

    /// <summary>Repeated pencil drawing on the left bus-stop fence section fallback.</summary>
    public static readonly RuleId BusStopFenceSectionPencilAlready = new("bus-stop.fence-section.pencil-already");

    /// <summary>Village stick-with-nails pickup rule.</summary>
    public static readonly RuleId VillageStickTake = new("village.stick.take");

    /// <summary>Bekish's dog stick-kill rule.</summary>
    public static readonly RuleId DogStickKill = new("dog.stick.kill");
}
