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

    /// <summary>Bedroom lamp look text.</summary>
    public static readonly TextKey BedroomLampLook = new("bedroom.lamp.look");

    /// <summary>Bedroom lamp joke message.</summary>
    public static readonly TextKey BedroomLampOn = new("bedroom.lamp.on");

    /// <summary>Bedroom lamp turned-off message.</summary>
    public static readonly TextKey BedroomLampOff = new("bedroom.lamp.off");

    /// <summary>Bedroom exit to hallway look text.</summary>
    public static readonly TextKey BedroomExitHallLook = new("bedroom.exit.hall.look");

    /// <summary>Living-room cabinet look text.</summary>
    public static readonly TextKey LivingCabinetLook = new("living.cabinet.look");

    /// <summary>Living-room cabinet already-open fallback.</summary>
    public static readonly TextKey LivingCabinetAlreadyOpen = new("living.cabinet.already-open");

    /// <summary>Open living-room cabinet look text.</summary>
    public static readonly TextKey LivingCabinetOpenLook = new("living.cabinet.open.look");

    /// <summary>Living-room cabinet already-closed fallback.</summary>
    public static readonly TextKey LivingCabinetAlreadyClosed = new("living.cabinet.already-closed");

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
}
