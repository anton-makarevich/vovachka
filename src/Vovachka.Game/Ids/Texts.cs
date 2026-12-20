using Sanet.Quest;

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
}
