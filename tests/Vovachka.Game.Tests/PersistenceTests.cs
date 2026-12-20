using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Persistence;
using Sanet.Vovachka.Game.Tests.Fixtures;

namespace Sanet.Vovachka.Game.Tests;

public class PersistenceTests
{
    [Fact]
    public void SaveSlotMetadata_FromSaveGame_ExtractsSnapshotFields()
    {
        var session = Act1TestDriver.NewSession();
        var save = session.CreateSave() with
        {
            Chapter = Chapters.Act2,
            Scene = Scenes.Street,
            Ending = Endings.ToiletAccident
        };

        var metadata = SaveSlotMetadata.FromSaveGame("slot-1", save);

        metadata.SlotId.ShouldBe("slot-1");
        metadata.SavedAtUtc.ShouldBe(Act1TestDriver.FixedNow);
        metadata.WorldId.ShouldBe("vovachka");
        metadata.WorldVersion.ShouldBe(1);
        metadata.Chapter.ShouldBe(Chapters.Act2);
        metadata.Scene.ShouldBe(Scenes.Street);
        metadata.Ending.ShouldBe(Endings.ToiletAccident);
    }

    [Fact]
    public void SaveSlotInfo_FromMetadata_DerivesKeysFromDefinitionAndLocalization()
    {
        var world = VovachkaWorld.Create();
        var time = new DateTimeOffset(2026, 3, 4, 5, 6, 7, TimeSpan.Zero);
        var metadata = new SaveSlotMetadata(
            "slot-2",
            time,
            "vovachka",
            1,
            Chapters.Act2,
            Scenes.Street,
            Endings.ToiletAccident);

        var info = SaveSlotInfo.FromMetadata(metadata, world);

        info.SlotId.ShouldBe("slot-2");
        info.SavedAtUtc.ShouldBe(time);
        info.Chapter.ShouldBe(Chapters.Act2);
        info.Scene.ShouldBe(Scenes.Street);
        info.Ending.ShouldBe(Endings.ToiletAccident);
        info.TitleKey.ShouldBe(Texts.SceneStreetName);
        info.DisplayTitleKey.ShouldBe(Texts.SceneStreetName);
        info.ChapterNameKey.ShouldBe(Texts.ChapterAct2Name);
        info.SceneNameKey.ShouldBe(Texts.SceneStreetName);

        var unknown = SaveSlotInfo.FromMetadata(
            metadata with { Chapter = new ChapterId("act9"), Scene = new SceneId("scene.unknown") },
            world);
        unknown.TitleKey.ShouldBe(Texts.SaveSlotUnknown);
        unknown.ChapterNameKey.ShouldBe(Texts.SaveSlotUnknown);
        unknown.SceneNameKey.ShouldBe(Texts.SaveSlotUnknown);
    }

    [Fact]
    public async Task Facade_SaveLoadListDelete_RoundTripsProgress()
    {
        var store = new InMemorySaveStore();
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow);
        Act1TestDriver.AcquireBagAndCloseWardrobe(quest.Session);
        Act1TestDriver.Act(quest.Session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallLetter));
        quest.Session.State.Inventory.Contains(Items.Letter).ShouldBeTrue();
        var savedAt = quest.Session.Clock.UtcNow;

        var info = await quest.SaveAsync("slot-1");

        info.SlotId.ShouldBe("slot-1");
        info.SavedAtUtc.ShouldBe(savedAt);
        info.Chapter.ShouldBe(Chapters.Act1);
        info.Scene.ShouldBe(Scenes.HomeHall);
        info.TitleKey.ShouldBe(Texts.SceneHomeHallName);
        info.ChapterNameKey.ShouldBe(Texts.ChapterAct1Name);
        info.SceneNameKey.ShouldBe(Texts.SceneHomeHallName);
        info.Ending.ShouldBeNull();
        store.Saves.ShouldContainKey("slot-1");

        var listed = await quest.ListSavesAsync();
        listed.ShouldHaveSingleItem().ShouldBe(info);

        quest.NewGame();
        quest.Session.State.Flags.ShouldNotContain(Flags.BagAcquired);
        quest.Session.State.Inventory.Contains(Items.Letter).ShouldBeFalse();

        var loaded = await quest.LoadAsync("slot-1");

        loaded.ShouldBeTrue();
        quest.Session.State.Flags.ShouldContain(Flags.BagAcquired);
        quest.Session.State.Inventory.Contains(Items.Letter).ShouldBeTrue();
        quest.Session.State.CurrentScene.ShouldBe(Scenes.HomeHall);
        quest.Session.State.CurrentSpawn.ShouldBe(Spawns.HomeHallStart);
        quest.Session.State.Scenes[Scenes.HomeHall].Hotspots[Hotspots.HallLetter]
            .VisibleOverride.ShouldBe(false);

        var deleted = await quest.DeleteSaveAsync("slot-1");
        deleted.ShouldBeTrue();
        (await quest.DeleteSaveAsync("slot-1")).ShouldBeFalse();
        (await quest.LoadAsync("slot-1")).ShouldBeFalse();
        (await quest.ListSavesAsync()).ShouldBeEmpty();
    }

    [Fact]
    public async Task Facade_LoadAsync_InvalidOrMissingSave_LeavesAnswerAndSessionUnchanged()
    {
        var store = new InMemorySaveStore();
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow);
        var sessionBefore = quest.Session;
        await store.SaveAsync(
            "bad-version",
            sessionBefore.CreateSave() with { FormatVersion = SaveGame.CurrentFormatVersion + 1 });

        var loadedInvalid = await quest.LoadAsync("bad-version");
        var loadedMissing = await quest.LoadAsync("missing");

        loadedInvalid.ShouldBeFalse();
        loadedMissing.ShouldBeFalse();
        quest.Session.ShouldBeSameAs(sessionBefore);
        quest.Session.State.CurrentScene.ShouldBe(Scenes.HomeHall);
    }

    [Fact]
    public void Facade_LoadContentAndNewGame_ResetToAct1Start()
    {
        var store = new InMemorySaveStore();
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow);
        Act1TestDriver.AcquireBagAndCloseWardrobe(quest.Session);
        quest.Session.State.Flags.ShouldContain(Flags.BagAcquired);

        var definition = quest.LoadContent();

        definition.WorldId.ShouldBe("vovachka");
        quest.Session.State.Flags.ShouldNotContain(Flags.BagAcquired);
        quest.Session.State.CurrentScene.ShouldBe(Scenes.HomeHall);
        Act1TestDriver.Act(quest.Session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallWardrobe));
        quest.Session.State.Flags.ShouldContain(Flags.HallWardrobeOpen);

        var newSession = quest.NewGame();

        newSession.State.Chapter.ShouldBe(Chapters.Act1);
        newSession.State.CurrentScene.ShouldBe(Scenes.HomeHall);
        newSession.State.Flags.ShouldNotContain(Flags.HallWardrobeOpen);
    }

    [Fact]
    public async Task Facade_SaveLoadListDelete_ForwardCancellationTokenToStore()
    {
        var store = Substitute.For<ISaveStore>();
        var metadata = new SaveSlotMetadata(
            "slot-9",
            Act1TestDriver.FixedNow,
            "vovachka",
            1,
            Chapters.Act1,
            Scenes.HomeHall);
        store.SaveAsync(Arg.Any<string>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        store.DeleteAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(true));
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<SaveSlotMetadata>>([metadata]));
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow);
        using var source = new CancellationTokenSource();
        var token = source.Token;

        var info = await quest.SaveAsync("slot-9", token);
        var deleted = await quest.DeleteSaveAsync("slot-9", token);
        var saves = await quest.ListSavesAsync(token);

        info.SlotId.ShouldBe("slot-9");
        deleted.ShouldBeTrue();
        await store.Received(1).SaveAsync("slot-9", Arg.Any<SaveGame>(), token);
        await store.Received(1).DeleteAsync("slot-9", token);
        await store.Received(1).ListAsync(token);
        saves.ShouldHaveSingleItem().ChapterNameKey.ShouldBe(Texts.ChapterAct1Name);
    }

    [Fact]
    public void Snapshot_MidSequence_RestoresWaitAndCompletesLampJoke()
    {
        var world = VovachkaWorld.Create();
        var session = new QuestSession(world, new QuestClock(Act1TestDriver.FixedNow));
        session.Navigation.NavigateTo(
            Scenes.HomeBedroom,
            Spawns.HomeBedroomFromHall,
            SceneTransitionStyle.Instant,
            SceneNavigationCause.Scripted);
        session.WalkTo(new ScenePoint(200, 270));
        session.Update(TimeSpan.FromSeconds(5));

        var outcome = session.Interact(new InteractionRequest(
            Verbs.Use,
            null,
            new InteractionTarget.Hotspot(Hotspots.BedroomLamp)));
        outcome.Accepted.ShouldBeTrue();
        outcome.PendingSequence.ShouldBe(Sequences.BedroomLamp);
        session.Update(TimeSpan.Zero);

        session.State.ActiveSequences[Sequences.BedroomLamp].StepIndex.ShouldBe(1);
        session.State.Flags.ShouldContain(Flags.BedroomLampOn);
        var save = session.CreateSave();
        save.ActiveSequences.ShouldHaveSingleItem().StepIndex.ShouldBe(1);

        var restored = new QuestSession(world, new QuestClock(Act1TestDriver.FixedNow));
        restored.Restore(save);

        restored.State.ActiveSequences[Sequences.BedroomLamp].StepIndex.ShouldBe(1);
        restored.State.ActiveSequences[Sequences.BedroomLamp].StepElapsed.ShouldBe(TimeSpan.Zero);
        restored.State.Flags.ShouldContain(Flags.BedroomLampOn);
        restored.Update(TimeSpan.FromMilliseconds(100)).ShouldBeEmpty();
        var completion = restored.Update(TimeSpan.FromMilliseconds(100));
        completion.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([Texts.BedroomLampOn]);
        restored.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Snapshot_MidDialogue_RestoresChoiceAndCompletes()
    {
        var world = VovachkaWorld.Create();
        var session = new QuestSession(world, new QuestClock(Act1TestDriver.FixedNow));
        Act1TestDriver.AcquireBagAndCloseWardrobe(session);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallLetter));
        session.Interact(new InteractionRequest(
            Verbs.Look,
            null,
            new InteractionTarget.InventoryItem(Items.Letter)));
        session.ContinueDialogue();
        var save = session.CreateSave();

        var restored = new QuestSession(world, new QuestClock(Act1TestDriver.FixedNow));
        restored.Restore(save);

        restored.State.ActiveDialogue.ShouldNotBeNull();
        restored.State.ActiveDialogue!.Dialogue.ShouldBe(Dialogues.GrandfatherLetter);
        restored.State.ActiveDialogue.NodeId.ShouldBe("close");
        var outcome = restored.ChooseDialogueOption("close");
        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<DialogueEndedEvent>()
            .ShouldContain(item => item.Dialogue == Dialogues.GrandfatherLetter);
        restored.State.ActiveDialogue.ShouldBeNull();
    }
}
