using Sanet.Quest;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable rule identifiers used by Act I content.</summary>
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

    /// <summary>Hallway exit to bedroom open-wardrobe walk fallback.</summary>
    public static readonly RuleId HallExitBedroomWalkBlocked = new("hall.exit.bedroom.walk-blocked");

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

    /// <summary>Hallway exit to living-room open-wardrobe use fallback.</summary>
    public static readonly RuleId HallExitLivingUseBlocked = new("hall.exit.living.use-blocked");

    /// <summary>Hallway exit to corridor look rule.</summary>
    public static readonly RuleId HallExitCorridorLook = new("hall.exit.corridor.look");

    /// <summary>Hallway exit to corridor walk rule.</summary>
    public static readonly RuleId HallExitCorridorWalk = new("hall.exit.corridor.walk");

    /// <summary>Hallway exit to corridor use rule.</summary>
    public static readonly RuleId HallExitCorridorUse = new("hall.exit.corridor.use");

    /// <summary>Hallway exit to corridor open-wardrobe walk fallback.</summary>
    public static readonly RuleId HallExitCorridorWalkBlocked = new("hall.exit.corridor.walk-blocked");

    /// <summary>Hallway exit to corridor open-wardrobe use fallback.</summary>
    public static readonly RuleId HallExitCorridorUseBlocked = new("hall.exit.corridor.use-blocked");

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

    /// <summary>Living-room cabinet look rule.</summary>
    public static readonly RuleId LivingCabinetLook = new("living.cabinet.look");

    /// <summary>Living-room cabinet open rule.</summary>
    public static readonly RuleId LivingCabinetOpen = new("living.cabinet.open");

    /// <summary>Living-room cabinet already-open fallback.</summary>
    public static readonly RuleId LivingCabinetAlreadyOpen = new("living.cabinet.already-open");

    /// <summary>Open living-room cabinet look rule.</summary>
    public static readonly RuleId LivingCabinetCloseLook = new("living.cabinet.close.look");

    /// <summary>Living-room cabinet close rule.</summary>
    public static readonly RuleId LivingCabinetClose = new("living.cabinet.close");

    /// <summary>Living-room cabinet already-closed fallback.</summary>
    public static readonly RuleId LivingCabinetAlreadyClosed = new("living.cabinet.already-closed");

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
}
