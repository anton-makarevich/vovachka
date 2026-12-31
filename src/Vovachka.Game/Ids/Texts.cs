using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable localization keys emitted by Vovachka content.</summary>
public static class Texts
{
    /// <summary>Generic fallback message.</summary>
    public static readonly TextKey WorldDefault = new("world.default");

    /// <summary>Fallback when the wardrobe is open.</summary>
    public static readonly TextKey HallCloseWardrobeFirst = new("hall.close-wardrobe-first");

    /// <summary>Unknown save-slot location fallback.</summary>
    public static readonly TextKey SaveSlotUnknown = new("save.slot.unknown");

    /// <summary>Hallway scene name.</summary>
    public static readonly TextKey SceneHomeHallName = new("scene.home.hall.name");

    /// <summary>Bedroom scene name.</summary>
    public static readonly TextKey SceneHomeBedroomName = new("scene.home.bedroom.name");

    /// <summary>Living-room scene name.</summary>
    public static readonly TextKey SceneHomeLivingName = new("scene.home.living.name");

    /// <summary>Corridor scene name.</summary>
    public static readonly TextKey SceneHomeCorridorName = new("scene.home.corridor.name");

    /// <summary>Street scene name.</summary>
    public static readonly TextKey SceneStreetName = new("scene.street.name");

    /// <summary>Act I chapter name.</summary>
    public static readonly TextKey ChapterAct1Name = new("chapter.act1.name");

    /// <summary>Act II chapter name.</summary>
    public static readonly TextKey ChapterAct2Name = new("chapter.act2.name");

    /// <summary>Walk verb display name.</summary>
    public static readonly TextKey VerbWalk = new("verb.walk");

    /// <summary>Use verb display name.</summary>
    public static readonly TextKey VerbUse = new("verb.use");

    /// <summary>Look verb display name.</summary>
    public static readonly TextKey VerbLook = new("verb.look");

    /// <summary>Hero actor display name.</summary>
    public static readonly TextKey ActorHeroName = new("actor.hero.name");

    /// <summary>Letter item name.</summary>
    public static readonly TextKey ItemLetterName = new("item.letter.name");

    /// <summary>Letter item description.</summary>
    public static readonly TextKey ItemLetterDescription = new("item.letter.description");

    /// <summary>Letter item look text.</summary>
    public static readonly TextKey ItemLetterLook = new("item.letter.look");

    /// <summary>Letter item use text.</summary>
    public static readonly TextKey ItemLetterUse = new("item.letter.use");

    /// <summary>Hammer item name.</summary>
    public static readonly TextKey ItemHammerName = new("item.hammer.name");

    /// <summary>Hammer item description.</summary>
    public static readonly TextKey ItemHammerDescription = new("item.hammer.description");

    /// <summary>Hammer item look text.</summary>
    public static readonly TextKey ItemHammerLook = new("item.hammer.look");

    /// <summary>Hammer item use text.</summary>
    public static readonly TextKey ItemHammerUse = new("item.hammer.use");

    /// <summary>Wallet item name.</summary>
    public static readonly TextKey ItemWalletName = new("item.wallet.name");

    /// <summary>Wallet item description.</summary>
    public static readonly TextKey ItemWalletDescription = new("item.wallet.description");

    /// <summary>Wallet item look text.</summary>
    public static readonly TextKey ItemWalletLook = new("item.wallet.look");

    /// <summary>Wallet item use text.</summary>
    public static readonly TextKey ItemWalletUse = new("item.wallet.use");

    /// <summary>Key item name.</summary>
    public static readonly TextKey ItemKeyName = new("item.key.name");

    /// <summary>Key item description.</summary>
    public static readonly TextKey ItemKeyDescription = new("item.key.description");

    /// <summary>Key item look text.</summary>
    public static readonly TextKey ItemKeyLook = new("item.key.look");

    /// <summary>Key item use text.</summary>
    public static readonly TextKey ItemKeyUse = new("item.key.use");

    /// <summary>Pencil item name.</summary>
    public static readonly TextKey ItemPencilName = new("item.pencil.name");

    /// <summary>Pencil item description.</summary>
    public static readonly TextKey ItemPencilDescription = new("item.pencil.description");

    /// <summary>Pencil item look text.</summary>
    public static readonly TextKey ItemPencilLook = new("item.pencil.look");

    /// <summary>Pencil item use text.</summary>
    public static readonly TextKey ItemPencilUse = new("item.pencil.use");

    /// <summary>Grandfather's letter document text.</summary>
    public static readonly TextKey DocumentGrandfatherLetter = new("document.grandfather-letter");

    /// <summary>Close option for the letter document.</summary>
    public static readonly TextKey DocumentGrandfatherLetterClose = new("document.grandfather-letter.close");

    /// <summary>Wardrobe look text.</summary>
    public static readonly TextKey HallWardrobeLook = new("hall.wardrobe.look");

    /// <summary>Wardrobe already-open fallback.</summary>
    public static readonly TextKey HallWardrobeAlreadyOpen = new("hall.wardrobe.already-open");

    /// <summary>Wardrobe door look text.</summary>
    public static readonly TextKey HallWardrobeDoorLook = new("hall.wardrobe.door.look");

    /// <summary>Wardrobe door already-closed fallback.</summary>
    public static readonly TextKey HallWardrobeDoorAlreadyClosed = new("hall.wardrobe.door.already-closed");

    /// <summary>Wardrobe interior look text.</summary>
    public static readonly TextKey HallWardrobeInteriorLook = new("hall.wardrobe.interior.look");

    /// <summary>Bag pickup message.</summary>
    public static readonly TextKey HallBagTaken = new("hall.bag.taken");

    /// <summary>Bag already-taken fallback.</summary>
    public static readonly TextKey HallBagAlreadyTaken = new("hall.bag.already-taken");

    /// <summary>Letter look text.</summary>
    public static readonly TextKey HallLetterLook = new("hall.letter.look");

    /// <summary>Letter pickup message.</summary>
    public static readonly TextKey HallLetterTaken = new("hall.letter.taken");

    /// <summary>Letter pickup refusal without the bag.</summary>
    public static readonly TextKey HallLetterNeedBag = new("hall.letter.need-bag");

    /// <summary>Hallway exit to bedroom look text.</summary>
    public static readonly TextKey HallExitBedroomLook = new("hall.exit.bedroom.look");

    /// <summary>Hallway exit to living room look text.</summary>
    public static readonly TextKey HallExitLivingLook = new("hall.exit.living.look");

    /// <summary>Hallway exit to corridor look text.</summary>
    public static readonly TextKey HallExitCorridorLook = new("hall.exit.corridor.look");

    /// <summary>Hallway exit to street look text.</summary>
    public static readonly TextKey HallExitStreetLook = new("hall.exit.street.look");

    /// <summary>Locked street door message.</summary>
    public static readonly TextKey HallExitStreetLocked = new("hall.exit.street.locked");

    /// <summary>Bedroom hammer look text.</summary>
    public static readonly TextKey BedroomHammerLook = new("bedroom.hammer.look");

    /// <summary>Bedroom hammer pickup message.</summary>
    public static readonly TextKey BedroomHammerTaken = new("bedroom.hammer.taken");

    /// <summary>Bedroom hammer refusal without the bag.</summary>
    public static readonly TextKey BedroomHammerNeedBag = new("bedroom.hammer.need-bag");

    /// <summary>Bedroom pencil look text.</summary>
    public static readonly TextKey BedroomPencilLook = new("bedroom.pencil.look");

    /// <summary>Bedroom pencil pickup message.</summary>
    public static readonly TextKey BedroomPencilTaken = new("bedroom.pencil.taken");

    /// <summary>Bedroom pencil refusal without the bag.</summary>
    public static readonly TextKey BedroomPencilNeedBag = new("bedroom.pencil.need-bag");

    /// <summary>Bedroom lamp look text.</summary>
    public static readonly TextKey BedroomLampLook = new("bedroom.lamp.look");

    /// <summary>Bedroom lamp joke message.</summary>
    public static readonly TextKey BedroomLampOn = new("bedroom.lamp.on");

    /// <summary>Bedroom lamp turned-off message.</summary>
    public static readonly TextKey BedroomLampOff = new("bedroom.lamp.off");

    /// <summary>Bedroom exit to hallway look text.</summary>
    public static readonly TextKey BedroomExitHallLook = new("bedroom.exit.hall.look");

    /// <summary>Living-room door look text.</summary>
    public static readonly TextKey LivingDoorLook = new("living.door.look");

    /// <summary>Living-room door already-open fallback.</summary>
    public static readonly TextKey LivingDoorAlreadyOpen = new("living.door.already-open");

    /// <summary>Open living-room door look text.</summary>
    public static readonly TextKey LivingDoorOpenLook = new("living.door.open.look");

    /// <summary>Living-room door already-closed fallback.</summary>
    public static readonly TextKey LivingDoorAlreadyClosed = new("living.door.already-closed");

    /// <summary>Living-room key look text.</summary>
    public static readonly TextKey LivingKeyLook = new("living.key.look");

    /// <summary>Living-room key pickup message.</summary>
    public static readonly TextKey LivingKeyTaken = new("living.key.taken");

    /// <summary>Living-room key refusal without the bag.</summary>
    public static readonly TextKey LivingKeyNeedBag = new("living.key.need-bag");

    /// <summary>Living-room wallet look text.</summary>
    public static readonly TextKey LivingWalletLook = new("living.wallet.look");

    /// <summary>Living-room wallet pickup message.</summary>
    public static readonly TextKey LivingWalletTaken = new("living.wallet.taken");

    /// <summary>Living-room wallet refusal without the bag.</summary>
    public static readonly TextKey LivingWalletNeedBag = new("living.wallet.need-bag");

    /// <summary>Living-room exit to hallway look text.</summary>
    public static readonly TextKey LivingExitHallLook = new("living.exit.hall.look");

    /// <summary>Corridor toilet look text.</summary>
    public static readonly TextKey CorridorToiletLook = new("corridor.toilet.look");

    /// <summary>Corridor toilet completion message.</summary>
    public static readonly TextKey CorridorToiletDone = new("corridor.toilet.done");

    /// <summary>Corridor toilet already-used fallback.</summary>
    public static readonly TextKey CorridorToiletAlreadyDone = new("corridor.toilet.already-done");

    /// <summary>Corridor bath look text.</summary>
    public static readonly TextKey CorridorBathLook = new("corridor.bath.look");

    /// <summary>Corridor bath use fallback.</summary>
    public static readonly TextKey CorridorBathUse = new("corridor.bath.use");

    /// <summary>Corridor kitchen look text.</summary>
    public static readonly TextKey CorridorKitchenLook = new("corridor.kitchen.look");

    /// <summary>Corridor kitchen use fallback.</summary>
    public static readonly TextKey CorridorKitchenUse = new("corridor.kitchen.use");

    /// <summary>Corridor exit to hallway look text.</summary>
    public static readonly TextKey CorridorExitHallLook = new("corridor.exit.hall.look");

    /// <summary>Street-entry forgotten-key joke.</summary>
    public static readonly TextKey StreetForgotKey = new("street.forgot-key");

    /// <summary>Street-entry toilet-accident ending message.</summary>
    public static readonly TextKey StreetToiletAccident = new("street.toilet-accident");

    /// <summary>Hero look message.</summary>
    public static readonly TextKey SelfLook = new("self.look");

    /// <summary>Hero hand-use message.</summary>
    public static readonly TextKey SelfUse = new("self.use");

    /// <summary>First self-hammer hit message.</summary>
    public static readonly TextKey SelfHammerHit1 = new("self.hammer.hit1");

    /// <summary>Second self-hammer hit message.</summary>
    public static readonly TextKey SelfHammerHit2 = new("self.hammer.hit2");

    /// <summary>Third self-hammer hit death message.</summary>
    public static readonly TextKey SelfHammerDeath = new("self.hammer.death");

    /// <summary>Key-used-on-letter joke.</summary>
    public static readonly TextKey InventoryLetterKeyJoke = new("inventory.letter.key-joke");

    /// <summary>Shared floor look text.</summary>
    public static readonly TextKey FloorLook = new("floor.look");

    /// <summary>Shared floor hand-use text.</summary>
    public static readonly TextKey FloorUse = new("floor.use");

    /// <summary>Shared hammer-on-wardrobe refusal.</summary>
    public static readonly TextKey WardrobeHammer = new("wardrobe.hammer");

    /// <summary>Shared door-without-lock refusal.</summary>
    public static readonly TextKey DoorWithoutLock = new("door.without-lock");

    /// <summary>Hallway wardrobe right panel look text.</summary>
    public static readonly TextKey HallWardrobePanelLook = new("hall.wardrobe.panel.look");

    /// <summary>Hallway wardrobe right panel use text.</summary>
    public static readonly TextKey HallWardrobePanelUse = new("hall.wardrobe.panel.use");

    /// <summary>Hallway shelf look text.</summary>
    public static readonly TextKey HallShelfLook = new("hall.shelf.look");

    /// <summary>Hallway shelf use text.</summary>
    public static readonly TextKey HallShelfUse = new("hall.shelf.use");

    /// <summary>Hallway hanger look text.</summary>
    public static readonly TextKey HallHangerLook = new("hall.hanger.look");

    /// <summary>Hallway hanger use text.</summary>
    public static readonly TextKey HallHangerUse = new("hall.hanger.use");

    /// <summary>Hammer-on-street-door text.</summary>
    public static readonly TextKey HallExitStreetHammer = new("hall.exit.street.hammer");

    /// <summary>Key-used-on-self joke.</summary>
    public static readonly TextKey SelfKeyJoke = new("self.key-joke");

    /// <summary>Bedroom wardrobe look text.</summary>
    public static readonly TextKey BedroomWardrobeLook = new("bedroom.wardrobe.look");

    /// <summary>Bedroom wardrobe use text.</summary>
    public static readonly TextKey BedroomWardrobeUse = new("bedroom.wardrobe.use");

    /// <summary>Bedroom table look text.</summary>
    public static readonly TextKey BedroomTableLook = new("bedroom.table.look");

    /// <summary>Bedroom table use text.</summary>
    public static readonly TextKey BedroomTableUse = new("bedroom.table.use");

    /// <summary>Hammer-on-bedroom-table text.</summary>
    public static readonly TextKey BedroomTableHammer = new("bedroom.table.hammer");

    /// <summary>Hammer-on-bedroom-lamp text.</summary>
    public static readonly TextKey BedroomLampHammer = new("bedroom.lamp.hammer");

    /// <summary>Bedroom lamp switch already-on text.</summary>
    public static readonly TextKey BedroomLampAlreadyOn = new("bedroom.lamp.already-on");

    /// <summary>Bedroom book look text.</summary>
    public static readonly TextKey BedroomBookLook = new("bedroom.book.look");

    /// <summary>Bedroom book use text.</summary>
    public static readonly TextKey BedroomBookUse = new("bedroom.book.use");

    /// <summary>Bedroom book pencil-drawing text.</summary>
    public static readonly TextKey BedroomBookDrawn = new("bedroom.book.drawn");

    /// <summary>Bedroom book repeated pencil-drawing fallback text.</summary>
    public static readonly TextKey BedroomBookDrawAlready = new("bedroom.book.draw-already");

    /// <summary>Living-room portrait look text.</summary>
    public static readonly TextKey LivingPortraitLook = new("living.portrait.look");

    /// <summary>Living-room portrait use text.</summary>
    public static readonly TextKey LivingPortraitUse = new("living.portrait.use");

    /// <summary>Hammer-on-living-room-portrait text.</summary>
    public static readonly TextKey LivingPortraitHammer = new("living.portrait.hammer");

    /// <summary>Living-room clock look text.</summary>
    public static readonly TextKey LivingClockLook = new("living.clock.look");

    /// <summary>Living-room TV look text.</summary>
    public static readonly TextKey LivingTvLook = new("living.tv.look");

    /// <summary>Living-room TV use text.</summary>
    public static readonly TextKey LivingTvUse = new("living.tv.use");

    /// <summary>Hammer-on-living-room-TV text.</summary>
    public static readonly TextKey LivingTvHammer = new("living.tv.hammer");

    /// <summary>Living-room foreground table look text.</summary>
    public static readonly TextKey LivingTableLook = new("living.table.look");

    /// <summary>Living-room foreground table use text.</summary>
    public static readonly TextKey LivingTableUse = new("living.table.use");

    /// <summary>Living-room table-book look text.</summary>
    public static readonly TextKey LivingTableBookLook = new("living.table-book.look");

    /// <summary>Living-room table-book use text.</summary>
    public static readonly TextKey LivingTableBookUse = new("living.table-book.use");

    /// <summary>Living-room foreground walk joke.</summary>
    public static readonly TextKey LivingForegroundWalk = new("living.foreground.walk");

    /// <summary>Key-on-corridor-toilet joke text.</summary>
    public static readonly TextKey CorridorToiletKeyJoke = new("corridor.toilet.key-joke");

    /// <summary>Open corridor toilet door look text.</summary>
    public static readonly TextKey CorridorToiletDoorLook = new("corridor.toilet.door.look");

    /// <summary>Key-on-corridor-bath joke text.</summary>
    public static readonly TextKey CorridorBathKeyJoke = new("corridor.bath.key-joke");

    /// <summary>Key-on-corridor-kitchen joke text.</summary>
    public static readonly TextKey CorridorKitchenKeyJoke = new("corridor.kitchen.key-joke");

    /// <summary>Corridor light-switch look text.</summary>
    public static readonly TextKey CorridorLightSwitchLook = new("corridor.light-switch.look");

    /// <summary>Policeman</summary>
    public static readonly TextKey ActorPolicemanName = new("actor.policeman.name");

    /// <summary>Near the shop. </summary>
    public static readonly TextKey SceneShopExteriorName = new("scene.shop.exterior.name");

    /// <summary>Near the pharmacy. </summary>
    public static readonly TextKey ScenePharmacyExteriorName = new("scene.pharmacy.exterior.name");

    /// <summary>In the shop. </summary>
    public static readonly TextKey SceneShopInteriorName = new("scene.shop.interior.name");

    /// <summary>In the pharmacy. </summary>
    public static readonly TextKey ScenePharmacyInteriorName = new("scene.pharmacy.interior.name");

    /// <summary>At the bus stop. </summary>
    public static readonly TextKey SceneBusStopName = new("scene.bus-stop.name");

    /// <summary>In the village. </summary>
    public static readonly TextKey SceneVillageName = new("scene.village.name");

    /// <summary>Act III: Deadly Battle</summary>
    public static readonly TextKey ChapterAct3Name = new("chapter.act3.name");

    /// <summary>Shopkeeper</summary>
    public static readonly TextKey SpeakerShopkeeper = new("speaker.shopkeeper");

    /// <summary>Pharmacist</summary>
    public static readonly TextKey SpeakerPharmacist = new("speaker.pharmacist");

    /// <summary>Policeman</summary>
    public static readonly TextKey SpeakerPoliceman = new("speaker.policeman");

    /// <summary>Bread</summary>
    public static readonly TextKey ItemBreadName = new("item.bread.name");

    /// <summary>Bread</summary>
    public static readonly TextKey ItemBreadDescription = new("item.bread.description");

    /// <summary>Bread</summary>
    public static readonly TextKey ItemBreadLook = new("item.bread.look");

    /// <summary>Baton</summary>
    public static readonly TextKey ItemBatonName = new("item.baton.name");

    /// <summary>Baton</summary>
    public static readonly TextKey ItemBatonDescription = new("item.baton.description");

    /// <summary>Baton</summary>
    public static readonly TextKey ItemBatonLook = new("item.baton.look");

    /// <summary>Milk</summary>
    public static readonly TextKey ItemMilkName = new("item.milk.name");

    /// <summary>Milk</summary>
    public static readonly TextKey ItemMilkDescription = new("item.milk.description");

    /// <summary>Milk</summary>
    public static readonly TextKey ItemMilkLook = new("item.milk.look");

    /// <summary>Cola</summary>
    public static readonly TextKey ItemColaName = new("item.cola.name");

    /// <summary>Cola</summary>
    public static readonly TextKey ItemColaDescription = new("item.cola.description");

    /// <summary>Cola</summary>
    public static readonly TextKey ItemColaLook = new("item.cola.look");

    /// <summary>Sausage</summary>
    public static readonly TextKey ItemSausageName = new("item.sausage.name");

    /// <summary>Half a sausage</summary>
    public static readonly TextKey ItemSausageDescription = new("item.sausage.description");

    /// <summary>Half a sausage</summary>
    public static readonly TextKey ItemSausageLook = new("item.sausage.look");

    /// <summary>Sleeping sausage</summary>
    public static readonly TextKey ItemSausageSleepingName = new("item.sausage.sleeping.name");

    /// <summary>Half a sleeping sausage</summary>
    public static readonly TextKey ItemSausageSleepingDescription = new("item.sausage.sleeping.description");

    /// <summary>Half a sleeping sausage</summary>
    public static readonly TextKey ItemSausageSleepingLook = new("item.sausage.sleeping.look");

    /// <summary>Doctor's sausage</summary>
    public static readonly TextKey ItemSausageDoctorsName = new("item.sausage.doctors.name");

    /// <summary>Half a doctor's sausage</summary>
    public static readonly TextKey ItemSausageDoctorsDescription = new("item.sausage.doctors.description");

    /// <summary>Half a doctor's sausage</summary>
    public static readonly TextKey ItemSausageDoctorsLook = new("item.sausage.doctors.look");

    /// <summary>Sleeping doctor's sausage</summary>
    public static readonly TextKey ItemSausageSleepingDoctorsName = new("item.sausage.sleeping-doctors.name");

    /// <summary>Half a sleeping sausage</summary>
    public static readonly TextKey ItemSausageSleepingDoctorsDescription = new("item.sausage.sleeping-doctors.description");

    /// <summary>Half a sleeping sausage</summary>
    public static readonly TextKey ItemSausageSleepingDoctorsLook = new("item.sausage.sleeping-doctors.look");

    /// <summary>Moonshine</summary>
    public static readonly TextKey ItemMoonshineName = new("item.moonshine.name");

    /// <summary>The shopkeeper brewed it herself</summary>
    public static readonly TextKey ItemMoonshineDescription = new("item.moonshine.description");

    /// <summary>The shopkeeper brewed it herself</summary>
    public static readonly TextKey ItemMoonshineLook = new("item.moonshine.look");

    /// <summary>Vitamins</summary>
    public static readonly TextKey ItemVitaminsName = new("item.vitamins.name");

    /// <summary>Vitamins are good for your health</summary>
    public static readonly TextKey ItemVitaminsDescription = new("item.vitamins.description");

    /// <summary>Vitamins are good for your health</summary>
    public static readonly TextKey ItemVitaminsLook = new("item.vitamins.look");

    /// <summary>Aspirin</summary>
    public static readonly TextKey ItemAspirinName = new("item.aspirin.name");

    /// <summary>Just aspirin...</summary>
    public static readonly TextKey ItemAspirinDescription = new("item.aspirin.description");

    /// <summary>Just aspirin...</summary>
    public static readonly TextKey ItemAspirinLook = new("item.aspirin.look");

    /// <summary>Sleeping pills</summary>
    public static readonly TextKey ItemSleepingPillsName = new("item.sleeping-pills.name");

    /// <summary>Sleeping pills (very strong)</summary>
    public static readonly TextKey ItemSleepingPillsDescription = new("item.sleeping-pills.description");

    /// <summary>Sleeping pills (very strong)</summary>
    public static readonly TextKey ItemSleepingPillsLook = new("item.sleeping-pills.look");

    /// <summary>I should use this item on something.</summary>
    public static readonly TextKey ItemUseGeneric = new("item.use.generic");

    /// <summary>Sidewalk</summary>
    public static readonly TextKey StreetSidewalkLook = new("street.sidewalk.look");

    /// <summary>I do not think I can lift this slab</summary>
    public static readonly TextKey StreetSidewalkUse = new("street.sidewalk.use");

    /// <summary>My house</summary>
    public static readonly TextKey StreetHouseLook = new("street.house.look");

    /// <summary>I do not want to become homeless</summary>
    public static readonly TextKey StreetHouseHammer = new("street.house.hammer");

    /// <summary>My entrance</summary>
    public static readonly TextKey StreetHomeEntranceLook = new("street.home-entrance.look");

    /// <summary>I did not take the key</summary>
    public static readonly TextKey StreetHomeEntranceUse = new("street.home-entrance.use");

    /// <summary>No matter how much I break it, I will not get home</summary>
    public static readonly TextKey StreetHomeEntranceHammer = new("street.home-entrance.hammer");

    /// <summary>The neighbors' windows</summary>
    public static readonly TextKey StreetNeighborWindowLook = new("street.neighbor-window.look");

    /// <summary>The window is closed from inside</summary>
    public static readonly TextKey StreetNeighborWindowUse = new("street.neighbor-window.use");

    /// <summary>I threw the hammer at the window</summary>
    public static readonly TextKey StreetWindowBreak = new("street.window.break");

    /// <summary>My handiwork!!!</summary>
    public static readonly TextKey StreetWindowBrokenLook = new("window.broken.look");

    /// <summary>I do not think I will repair this</summary>
    public static readonly TextKey StreetWindowBrokenUse = new("window.broken.use");

    /// <summary>They are open until seven</summary>
    public static readonly TextKey ShopExteriorNoticeLook = new("shop-exterior.notice.look");

    /// <summary>I do not need this piece of paper</summary>
    public static readonly TextKey ShopExteriorNoticeUse = new("shop-exterior.notice.use");

    /// <summary>Groceries</summary>
    public static readonly TextKey ShopExteriorGoodsLook = new("shop-exterior.goods.look");

    /// <summary>And how would I climb up there?</summary>
    public static readonly TextKey ShopExteriorGoodsUse = new("shop-exterior.goods.use");

    /// <summary>I threw the hammer at the shop window</summary>
    public static readonly TextKey ShopExteriorWindowBreak = new("shop-exterior.window.break");

    /// <summary>Groceries for every taste</summary>
    public static readonly TextKey ShopExteriorShopWindowLook = new("shop-exterior.shop-window.look");

    /// <summary>All of this is painted on</summary>
    public static readonly TextKey ShopExteriorShopWindowUse = new("shop-exterior.shop-window.use");

    /// <summary>The entrance to the grocery shop</summary>
    public static readonly TextKey ShopExteriorEntranceLook = new("shop-exterior.entrance.look");

    /// <summary>Aspirin, vitamins and... sleeping pills</summary>
    public static readonly TextKey PharmacyExteriorWindowLook = new("pharmacy-exterior.window.look");

    /// <summary>To buy all this, I need to go inside</summary>
    public static readonly TextKey PharmacyExteriorWindowUse = new("pharmacy-exterior.window.use");

    /// <summary>The entrance to the pharmacy</summary>
    public static readonly TextKey PharmacyExteriorEntranceLook = new("pharmacy-exterior.entrance.look");

    /// <summary>Pharmacy</summary>
    public static readonly TextKey PharmacyExteriorSignLook = new("pharmacy-exterior.sign.look");

    /// <summary>I have no time for mountaineering</summary>
    public static readonly TextKey PharmacyExteriorSignUse = new("pharmacy-exterior.sign.use");

    /// <summary>Some sturdy building</summary>
    public static readonly TextKey PharmacyExteriorBuildingLook = new("pharmacy-exterior.building.look");

    /// <summary>It would take me forty years to dismantle this wall</summary>
    public static readonly TextKey PharmacyExteriorBuildingUse = new("pharmacy-exterior.building.use");

    /// <summary>Bread</summary>
    public static readonly TextKey ShopInteriorBreadLook = new("shop-interior.bread.look");

    /// <summary>Baton</summary>
    public static readonly TextKey ShopInteriorBatonLook = new("shop-interior.baton.look");

    /// <summary>Milk</summary>
    public static readonly TextKey ShopInteriorMilkLook = new("shop-interior.milk.look");

    /// <summary>Cola</summary>
    public static readonly TextKey ShopInteriorColaLook = new("shop-interior.cola.look");

    /// <summary>The sausages are here</summary>
    public static readonly TextKey ShopInteriorSausageLook = new("shop-interior.sausage.look");

    /// <summary>To buy it you need to talk to the shopkeeper</summary>
    public static readonly TextKey ShopInteriorBuyAtSeller = new("shop-interior.buy-at-seller");

    /// <summary>Grandfather's milk is much better</summary>
    public static readonly TextKey ShopInteriorMilkUse = new("shop-interior.milk.use");

    /// <summary>Moonshine</summary>
    public static readonly TextKey ShopInteriorMoonshineLook = new("shop-interior.moonshine.look");

    /// <summary>Why do I need it? Grandfather has moonshine</summary>
    public static readonly TextKey ShopInteriorMoonshineUse = new("shop-interior.moonshine.use");

    /// <summary>It says what goods are sold here</summary>
    public static readonly TextKey ShopInteriorSignLook = new("shop-interior.sign.look");

    /// <summary>You cannot buy this sign</summary>
    public static readonly TextKey ShopInteriorSignUse = new("shop-interior.sign.use");

    /// <summary>The shop floor</summary>
    public static readonly TextKey ShopInteriorFloorLook = new("shop-interior.floor.look");

    /// <summary>This is not a circus; I will not walk on my hands</summary>
    public static readonly TextKey ShopInteriorFloorUse = new("shop-interior.floor.use");

    /// <summary>The exit to the street</summary>
    public static readonly TextKey ShopInteriorExitLook = new("shop-interior.exit.look");

    /// <summary>The window to the street</summary>
    public static readonly TextKey ShopInteriorWindowLook = new("shop-interior.window.look");

    /// <summary>The cash register</summary>
    public static readonly TextKey ShopInteriorRegisterLook = new("shop-interior.register.look");

    /// <summary>The cashier will add it all up</summary>
    public static readonly TextKey ShopInteriorRegisterUse = new("shop-interior.register.use");

    /// <summary>Sells here</summary>
    public static readonly TextKey ShopInteriorCashierLook = new("shop-interior.cashier.look");

    /// <summary>Shop bread shelf label</summary>
    public static readonly TextKey ShopInteriorBreadLabel = new("shop-interior.bread-label");

    /// <summary>Shop drinks shelf label</summary>
    public static readonly TextKey ShopInteriorDrinksLabel = new("shop-interior.drinks-label");

    /// <summary>Shop sausage shelf label</summary>
    public static readonly TextKey ShopInteriorSausageLabel = new("shop-interior.sausage-label");

    /// <summary>Vitamins</summary>
    public static readonly TextKey PharmacyInteriorVitaminsLook = new("pharmacy-interior.vitamins.look");

    /// <summary>Pharmacy vitamins shelf label</summary>
    public static readonly TextKey PharmacyInteriorVitaminsLabel = new("pharmacy-interior.vitamins-label");

    /// <summary>Pharmacy medicine shelf label</summary>
    public static readonly TextKey PharmacyInteriorMedicineLabel = new("pharmacy-interior.medicine-label");

    /// <summary>Aspirin</summary>
    public static readonly TextKey PharmacyInteriorAspirinLook = new("pharmacy-interior.aspirin.look");

    /// <summary>Sleeping pills... behind the glass</summary>
    public static readonly TextKey PharmacyInteriorCabinetLook = new("pharmacy-interior.cabinet.look");

    /// <summary>BEHIND THE GLASS</summary>
    public static readonly TextKey PharmacyInteriorCabinetUse = new("pharmacy-interior.cabinet.use");

    /// <summary>Police! Hooligans are robbing us!</summary>
    public static readonly TextKey PharmacyInteriorBreakMessage = new("pharmacy-interior.break-message");

    /// <summary>The entire stock is behind unbreakable glass</summary>
    public static readonly TextKey PharmacyInteriorCabinetSignLook = new("pharmacy-interior.cabinet-sign.look");

    /// <summary>BEHIND UNBREAKABLE GLASS</summary>
    public static readonly TextKey PharmacyInteriorCabinetSignUse = new("pharmacy-interior.cabinet-sign.use");

    /// <summary>Bus stop</summary>
    public static readonly TextKey BusStopSignLook = new("bus-stop.sign.look");

    /// <summary>Do I look like a mountaineer?</summary>
    public static readonly TextKey BusStopSignUse = new("bus-stop.sign.use");

    /// <summary>My bus will arrive soon</summary>
    public static readonly TextKey BusStopScheduleLook = new("bus-stop.schedule.look");

    /// <summary>Some nonsense about grown-up service on buses...</summary>
    public static readonly TextKey BusStopInformationLook = new("bus-stop.information.look");

    /// <summary>You can buy tickets to the village here</summary>
    public static readonly TextKey BusStopTicketLook = new("bus-stop.ticket.look");

    /// <summary>A clean fence</summary>
    public static readonly TextKey BusStopFenceLook = new("bus-stop.fence.look");

    /// <summary>I will not climb over here</summary>
    public static readonly TextKey BusStopFenceUse = new("bus-stop.fence.use");

    /// <summary>Even if I climb over, will it help? Do I have to take the fence apart?</summary>
    public static readonly TextKey BusStopFenceSectionUse = new("bus-stop.fence-section.use");

    /// <summary>My friend Vasya wrote it (or maybe pooped it)</summary>
    public static readonly TextKey BusStopFenceInscriptionLook = new("bus-stop.fence-inscription.look");

    /// <summary>I will not climb over here</summary>
    public static readonly TextKey BusStopFenceInscriptionUse = new("bus-stop.fence-inscription.use");

    /// <summary>Pencil drawing on the clean bus-stop fence message</summary>
    public static readonly TextKey BusStopFenceDrawn = new("bus-stop.fence.drawn");

    /// <summary>Repeated pencil drawing on the clean bus-stop fence fallback message</summary>
    public static readonly TextKey BusStopFenceDrawAlready = new("bus-stop.fence.draw-already");

    /// <summary>A cop!!! I need to run</summary>
    public static readonly TextKey PolicemanLook = new("policeman.look");

    /// <summary>I think my chances in a fistfight are slim</summary>
    public static readonly TextKey PolicemanUse = new("policeman.use");

    /// <summary>Thank you, I was just looking for somewhere to drink</summary>
    public static readonly TextKey PolicemanMoonshine = new("policeman.moonshine");

    /// <summary>Vovachka will spend the next 15 days in the police station</summary>
    public static readonly TextKey PolicemanArrested = new("policeman.arrested");

    /// <summary>Water, not milk. Grandfather's is much better</summary>
    public static readonly TextKey SelfMilk = new("self.milk");

    /// <summary>American poison, but it is drinkable</summary>
    public static readonly TextKey SelfCola = new("self.cola");

    /// <summary>I do not drink any rubbish!!!</summary>
    public static readonly TextKey SelfMoonshine = new("self.moonshine");

    /// <summary>I stuffed all the sleeping pills into the sausage, now I have a sleeping sausage</summary>
    public static readonly TextKey SausageSleepingMade = new("inventory.sausage.sleeping-made");

    /// <summary>I stuffed all the vitamins into the sausage, now I have a 'doctor's' sausage</summary>
    public static readonly TextKey SausageDoctorsVitaminsMade = new("inventory.sausage.doctors-vitamins-made");

    /// <summary>I stuffed all the aspirin into the sausage, now I have a 'doctor's' sausage</summary>
    public static readonly TextKey SausageDoctorsAspirinMade = new("inventory.sausage.doctors-aspirin-made");

    /// <summary>If we are mixing, then mixing: not a sausage, but a Molotov cocktail...</summary>
    public static readonly TextKey SausageMolotov = new("inventory.sausage.molotov");

    /// <summary>I will not hit bread!</summary>
    public static readonly TextKey BreadHitRefusal = new("inventory.bread.hit-refusal");

    /// <summary>Grandfather will oversleep and forget to feed the pigs, hee-hee</summary>
    public static readonly TextKey SleepingPillsOnBread = new("inventory.sleeping-pills.bread");

    /// <summary>Right! Why take milk to the village?</summary>
    public static readonly TextKey HammerOnMilk = new("inventory.milk.hammer");

    /// <summary>Right! Why take moonshine to the village?</summary>
    public static readonly TextKey HammerOnMoonshine = new("inventory.moonshine.hammer");

    /// <summary>The bottle is glass!!!</summary>
    public static readonly TextKey HammerOnCola = new("inventory.cola.hammer");

    /// <summary>If I do that, the key might break</summary>
    public static readonly TextKey HammerOnKey = new("inventory.key.hammer");

    /// <summary>And what is this supposed to be?</summary>
    public static readonly TextKey HammerOnSausage = new("inventory.sausage.hammer");

    /// <summary>What are you going to buy?</summary>
    public static readonly TextKey ShopGreeting = new("dialogue.shop.greeting");

    /// <summary>Bread, 19 rubles</summary>
    public static readonly TextKey ShopBreadOption = new("dialogue.shop.bread");

    /// <summary>Baton, 27 rubles</summary>
    public static readonly TextKey ShopBatonOption = new("dialogue.shop.baton");

    /// <summary>Milk, 29 rubles</summary>
    public static readonly TextKey ShopMilkOption = new("dialogue.shop.milk");

    /// <summary>Cola, 34 rubles</summary>
    public static readonly TextKey ShopColaOption = new("dialogue.shop.cola");

    /// <summary>Moonshine, 30 rubles</summary>
    public static readonly TextKey ShopMoonshineOption = new("dialogue.shop.moonshine");

    /// <summary>Sausage, 45 rubles</summary>
    public static readonly TextKey ShopSausageOption = new("dialogue.shop.sausage");

    /// <summary>That is all</summary>
    public static readonly TextKey ShopLeaveOption = new("dialogue.shop.leave");

    /// <summary>Not enough money</summary>
    public static readonly TextKey ShopNoMoney = new("dialogue.shop.no-money");

    /// <summary>We do not sell moonshine to children, but if you have money I will sell you my personal moonshine for 30 rubles.</summary>
    public static readonly TextKey ShopMoonshineOffer = new("dialogue.shop.moonshine-offer");

    /// <summary>We do not sell moonshine to children</summary>
    public static readonly TextKey ShopMoonshineDenied = new("dialogue.shop.moonshine-denied");

    /// <summary>Thank you for your purchase</summary>
    public static readonly TextKey ShopThanks = new("dialogue.shop.thanks");

    /// <summary>Vitamins, 38 rubles</summary>
    public static readonly TextKey PharmacyVitaminsOption = new("dialogue.pharmacy.vitamins");

    /// <summary>Aspirin, 48 rubles</summary>
    public static readonly TextKey PharmacyAspirinOption = new("dialogue.pharmacy.aspirin");

    /// <summary>Sleeping pills, 59 rubles</summary>
    public static readonly TextKey PharmacySleepingOption = new("dialogue.pharmacy.sleeping");

    /// <summary>Prescription only</summary>
    public static readonly TextKey PharmacyPrescription = new("dialogue.pharmacy.prescription");

    /// <summary>       Where are we going?</summary>
    public static readonly TextKey BusGreeting = new("dialogue.bus.greeting");

    /// <summary>To Savichi, 56 rubles</summary>
    public static readonly TextKey BusSavichiOption = new("dialogue.bus.savichi");

    /// <summary>To Varoni, 54 rubles</summary>
    public static readonly TextKey BusVaroniOption = new("dialogue.bus.varoni");

    /// <summary>To Poci, 52 rubles</summary>
    public static readonly TextKey BusPociOption = new("dialogue.bus.poci");

    /// <summary>Nowhere</summary>
    public static readonly TextKey BusLeaveOption = new("dialogue.bus.leave");

    /// <summary>Vovachka arrived in some unknown village and wandered there until his death in 2064</summary>
    public static readonly TextKey BusWrongVillage = new("bus.wrong-village");


    /// <summary>Bekish's dog.</summary>
    public static readonly TextKey ActorDogName = new("actor.dog.name");

    /// <summary>Grandfather speaker name.</summary>
    public static readonly TextKey SpeakerGrandfather = new("speaker.grandfather");

    /// <summary>Grandmother speaker name.</summary>
    public static readonly TextKey SpeakerGrandmother = new("speaker.grandmother");

    /// <summary>Near Bekish's yard.</summary>
    public static readonly TextKey SceneBekishYardName = new("scene.bekish.yard.name");

    /// <summary>At grandfather's yard.</summary>
    public static readonly TextKey SceneGrandfatherYardName = new("scene.grandfather.yard.name");

    /// <summary>Village sign label for grandfather.</summary>
    public static readonly TextKey VillageLabelGrandfather = new("village.label.grandfather");

    /// <summary>Village sign label for Bekish.</summary>
    public static readonly TextKey VillageLabelBekish = new("village.label.bekish");

    /// <summary>Village sign label for Varoni.</summary>
    public static readonly TextKey VillageLabelVaroni = new("village.label.varoni");

    /// <summary>Stick with nails item name.</summary>
    public static readonly TextKey ItemStickNailsName = new("item.stick-nails.name");

    /// <summary>Stick with nails item description.</summary>
    public static readonly TextKey ItemStickNailsDescription = new("item.stick-nails.description");

    /// <summary>Stick with nails item look text.</summary>
    public static readonly TextKey ItemStickNailsLook = new("item.stick-nails.look");

    /// <summary>Village stick pickup look text.</summary>
    public static readonly TextKey VillageStickLook = new("village.stick.look");

    /// <summary>Village stick pickup message.</summary>
    public static readonly TextKey VillageStickTaken = new("village.stick.taken");

    /// <summary>Act III path look text.</summary>
    public static readonly TextKey VillagePathLook = new("village.path.look");

    /// <summary>Act III path use text.</summary>
    public static readonly TextKey VillagePathUse = new("village.path.use");

    /// <summary>Village road use text.</summary>
    public static readonly TextKey VillageRoadUse = new("village.road.use");

    /// <summary>Act III fence look text.</summary>
    public static readonly TextKey VillageFenceLook = new("village.fence.look");

    /// <summary>Act III fence use text.</summary>
    public static readonly TextKey VillageFenceUse = new("village.fence.use");

    /// <summary>Act III field look text.</summary>
    public static readonly TextKey VillageFieldLook = new("village.field.look");

    /// <summary>Act III field walk text.</summary>
    public static readonly TextKey VillageFieldWalk = new("village.field.walk");

    /// <summary>Act III bushes look text.</summary>
    public static readonly TextKey VillageBushesLook = new("village.bushes.look");

    /// <summary>Act III bushes walk text.</summary>
    public static readonly TextKey VillageBushesWalk = new("village.bushes.walk");

    /// <summary>Act III tower look text.</summary>
    public static readonly TextKey VillageTowerLook = new("village.tower.look");

    /// <summary>Village tower use text.</summary>
    public static readonly TextKey VillageTowerUse = new("village.tower.use");

    /// <summary>Village forest look text.</summary>
    public static readonly TextKey VillageForestLook = new("village.forest.look");

    /// <summary>Village forest walk text.</summary>
    public static readonly TextKey VillageForestWalk = new("village.forest.walk");

    /// <summary>Act III pear tree look text.</summary>
    public static readonly TextKey VillagePearLook = new("village.pear.look");

    /// <summary>Act III pear tree use text.</summary>
    public static readonly TextKey VillagePearUse = new("village.pear.use");

    /// <summary>Village pole look text.</summary>
    public static readonly TextKey VillagePoleLook = new("village.pole.look");

    /// <summary>Village pole use text.</summary>
    public static readonly TextKey VillagePoleUse = new("village.pole.use");

    /// <summary>Village Varoni sign look text.</summary>
    public static readonly TextKey VillageSignVaroniLook = new("village.sign.varoni.look");

    /// <summary>Village Bekish sign look text.</summary>
    public static readonly TextKey VillageSignBekishLook = new("village.sign.bekish.look");

    /// <summary>Village grandfather sign look text.</summary>
    public static readonly TextKey VillageSignGrandfatherLook = new("village.sign.grandfather.look");

    /// <summary>Bekish gate look text.</summary>
    public static readonly TextKey BekishGateLook = new("bekish.gate.look");

    /// <summary>Bekish gate use text.</summary>
    public static readonly TextKey BekishGateUse = new("bekish.gate.use");

    /// <summary>Bekish cellar look text.</summary>
    public static readonly TextKey BekishCellarLook = new("bekish.cellar.look");

    /// <summary>Bekish cellar use text.</summary>
    public static readonly TextKey BekishCellarUse = new("bekish.cellar.use");

    /// <summary>Bekish Yas house look text.</summary>
    public static readonly TextKey BekishYasHouseLook = new("bekish.yas-house.look");

    /// <summary>Bekish Yas house walk text.</summary>
    public static readonly TextKey BekishYasHouseWalk = new("bekish.yas-house.walk");

    /// <summary>Bekish house look text.</summary>
    public static readonly TextKey BekishHouseLook = new("bekish.house.look");

    /// <summary>Bekish house use text.</summary>
    public static readonly TextKey BekishHouseUse = new("bekish.house.use");

    /// <summary>Grandfather yard look text.</summary>
    public static readonly TextKey GrandfatherYardLook = new("grandfather.yard.look");

    /// <summary>Grandfather yard use text.</summary>
    public static readonly TextKey GrandfatherYardUse = new("grandfather.yard.use");

    /// <summary>Grandfather house entrance look text.</summary>
    public static readonly TextKey GrandfatherHouseEntranceLook = new("grandfather.house.entrance.look");

    /// <summary>Grandfather house entrance use text.</summary>
    public static readonly TextKey GrandfatherHouseEntranceUse = new("grandfather.house.entrance.use");

    /// <summary>Grandfather house look text.</summary>
    public static readonly TextKey GrandfatherHouseLook = new("grandfather.house.look");

    /// <summary>Grandfather house use text.</summary>
    public static readonly TextKey GrandfatherHouseUse = new("grandfather.house.use");

    /// <summary>Grandfather roof use text.</summary>
    public static readonly TextKey GrandfatherRoofUse = new("grandfather.roof.use");

    /// <summary>Grandfather antenna look text.</summary>
    public static readonly TextKey GrandfatherAntennaLook = new("grandfather.antenna.look");

    /// <summary>Grandfather antenna use text.</summary>
    public static readonly TextKey GrandfatherAntennaUse = new("grandfather.antenna.use");

    /// <summary>Grandfather tower use text.</summary>
    public static readonly TextKey GrandfatherTowerUse = new("grandfather.tower.use");

    /// <summary>Grandfather flowers look text.</summary>
    public static readonly TextKey GrandfatherFlowersLook = new("grandfather.flowers.look");

    /// <summary>Dog look text before the chase starts.</summary>
    public static readonly TextKey DogLookFar = new("dog.look.far");

    /// <summary>Dog look text while chasing or asleep.</summary>
    public static readonly TextKey DogLook = new("dog.look");

    /// <summary>Dog hand-use text.</summary>
    public static readonly TextKey DogUse = new("dog.use");

    /// <summary>Dog walk text in the village.</summary>
    public static readonly TextKey DogWalkVillage = new("dog.walk.village");

    /// <summary>Dog walk text in Bekish yard.</summary>
    public static readonly TextKey DogWalkBekish = new("dog.walk.bekish");

    /// <summary>Dog interaction text when too far.</summary>
    public static readonly TextKey DogTooFar = new("dog.too-far");

    /// <summary>Dog sleeping sausage message.</summary>
    public static readonly TextKey DogSleepingSausage = new("dog.sausage.sleeping");

    /// <summary>Dog regular sausage message.</summary>
    public static readonly TextKey DogAteSausage = new("dog.sausage");

    /// <summary>Dog wake message.</summary>
    public static readonly TextKey DogWakes = new("dog.wake");

    /// <summary>Dog hammer scare message.</summary>
    public static readonly TextKey DogHammer = new("dog.hammer");

    /// <summary>Dog stick miss message.</summary>
    public static readonly TextKey DogStickTooFast = new("dog.stick.too-fast");

    /// <summary>Dog killed message.</summary>
    public static readonly TextKey DogDead = new("dog.dead");

    /// <summary>Dog catches the hero message.</summary>
    public static readonly TextKey DogCatch = new("dog.catch");

    /// <summary>Grandfather win message.</summary>
    public static readonly TextKey WinGrandfatherThanks = new("grandfather.win.thanks");

    /// <summary>Grandmother bread bonus win message.</summary>
    public static readonly TextKey WinBreadLine = new("grandfather.win.bread");

    /// <summary>Win ending message.</summary>
    public static readonly TextKey WinCongratulations = new("win.congratulations");
}
