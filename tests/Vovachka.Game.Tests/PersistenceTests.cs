using Sanet.Quest.Core;
using Sanet.Quest.Persistence;
using Sanet.Quest.Rules;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Persistence;
using Sanet.Vovachka.Game.Tests.Fixtures;

namespace Sanet.Vovachka.Game.Tests;

public class PersistenceTests
{
    private static readonly DateTimeOffset WrittenNow = new(2026, 4, 5, 6, 7, 8, TimeSpan.Zero);

    [Fact]
    public void SaveSlotMetadata_FromSaveGame_ExtractsSnapshotAndWriteFields()
    {
        var session = Act1TestDriver.NewSession();
        var save = session.CreateSave() with
        {
            Chapter = Chapters.Act2,
            Scene = Scenes.Street,
            Ending = Endings.ToiletAccident
        };

        var metadata = SaveSlotMetadata.FromSaveGame("slot-1", save, WrittenNow, "save-1");

        metadata.SlotId.ShouldBe("slot-1");
        metadata.SavedAtUtc.ShouldBe(Act1TestDriver.FixedNow);
        metadata.WrittenAtUtc.ShouldBe(WrittenNow);
        metadata.SaveId.ShouldBe("save-1");
        metadata.WorldId.ShouldBe("vovachka");
        metadata.WorldVersion.ShouldBe(1);
        metadata.Chapter.ShouldBe(Chapters.Act2);
        metadata.Scene.ShouldBe(Scenes.Street);
        metadata.Ending.ShouldBe(Endings.ToiletAccident);

        var info = SaveSlotInfo.FromSaveGame(
            "slot-1",
            save,
            VovachkaWorld.Create(),
            WrittenNow,
            "save-1");
        info.SlotId.ShouldBe("slot-1");
        info.WrittenAtUtc.ShouldBe(WrittenNow);
        info.SaveId.ShouldBe("save-1");
        info.IsCompatible.ShouldBeTrue();
    }

    [Fact]
    public void SaveSlotInfo_FromMetadata_DerivesKeysCompatibilityAndWriteFields()
    {
        var world = VovachkaWorld.Create();
        var savedAt = new DateTimeOffset(2026, 3, 4, 5, 6, 7, TimeSpan.Zero);
        var metadata = new SaveSlotMetadata(
            "slot-2",
            savedAt,
            "vovachka",
            1,
            Chapters.Act2,
            Scenes.Street,
            WrittenNow,
            "save-2",
            Endings.ToiletAccident);

        var info = SaveSlotInfo.FromMetadata(metadata, world);

        info.SlotId.ShouldBe("slot-2");
        info.SavedAtUtc.ShouldBe(savedAt);
        info.WrittenAtUtc.ShouldBe(WrittenNow);
        info.SaveId.ShouldBe("save-2");
        info.IsCompatible.ShouldBeTrue();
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
        unknown.IsCompatible.ShouldBeFalse();

        SaveSlotInfo.FromMetadata(metadata with { Chapter = new ChapterId("act9") }, world)
            .IsCompatible.ShouldBeFalse();
        SaveSlotInfo.FromMetadata(metadata with { WorldId = "other-world" }, world)
            .IsCompatible.ShouldBeFalse();
        SaveSlotInfo.FromMetadata(metadata with { WorldVersion = 2 }, world)
            .IsCompatible.ShouldBeFalse();
    }

    [Fact]
    public void ChapterCatalog_ProvidesNameKeyForEveryWorldChapter()
    {
        var world = VovachkaWorld.Create();

        foreach (var chapter in world.Chapters)
        {
            ChapterCatalog.TryGetNameKey(chapter.Id, out var nameKey)
                .ShouldBeTrue($"Chapter '{chapter.Id}' needs a registered name key.");
            nameKey.ShouldBe(
                chapter.Id == Chapters.Act1
                    ? Texts.ChapterAct1Name
                    : chapter.Id == Chapters.Act2
                        ? Texts.ChapterAct2Name
                        : Texts.ChapterAct3Name);
        }

        ChapterCatalog.TryGetNameKey(new ChapterId("act-missing"), out _).ShouldBeFalse();
    }

    [Fact]
    public async Task Facade_SaveLoadListDelete_RoundTripsProgress()
    {
        var store = new InMemorySaveStore();
        var time = new ManualTimeProvider(WrittenNow);
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow, time);
        Act1TestDriver.DismissIntro(quest.Session);
        Act1TestDriver.AcquireBagAndCloseWardrobe(quest.Session);
        Act1TestDriver.Act(quest.Session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallLetter));
        quest.Session.State.Inventory.Contains(Items.Letter).ShouldBeTrue();
        var savedAt = quest.Session.Clock.UtcNow;

        var info = await quest.SaveAsync("slot-1");

        info.SlotId.ShouldBe("slot-1");
        info.SavedAtUtc.ShouldBe(savedAt);
        info.WrittenAtUtc.ShouldBe(WrittenNow);
        info.SaveId.ShouldNotBeNullOrWhiteSpace();
        info.IsCompatible.ShouldBeTrue();
        info.Chapter.ShouldBe(Chapters.Act1);
        info.Scene.ShouldBe(Scenes.HomeHall);
        info.TitleKey.ShouldBe(Texts.SceneHomeHallName);
        info.ChapterNameKey.ShouldBe(Texts.ChapterAct1Name);
        info.SceneNameKey.ShouldBe(Texts.SceneHomeHallName);
        info.Ending.ShouldBeNull();
        store.Saves.ShouldContainKey("slot-1");
        store.GetMetadata("slot-1")!.SaveId.ShouldBe(info.SaveId);

        var listed = await quest.ListSavesAsync();
        listed.ShouldHaveSingleItem().ShouldBe(info);

        quest.NewGame();
        quest.Session.State.Flags.ShouldNotContain(Flags.BagAcquired);
        quest.Session.State.Inventory.Contains(Items.Letter).ShouldBeFalse();

        var loaded = await quest.LoadGameAsync("slot-1");

        loaded.ShouldBe(QuestLoadResult.Loaded);
        quest.Session.State.Flags.ShouldContain(Flags.BagAcquired);
        quest.Session.State.Inventory.Contains(Items.Letter).ShouldBeTrue();
        quest.Session.State.CurrentScene.ShouldBe(Scenes.HomeHall);
        quest.Session.State.CurrentSpawn.ShouldBe(Spawns.HomeHallStart);
        quest.Session.State.Scenes[Scenes.HomeHall].Hotspots[Hotspots.HallLetter]
            .VisibleOverride.ShouldBe(false);

        quest.NewGame();
        (await quest.LoadAsync("slot-1")).ShouldBeTrue();
        quest.Session.State.Inventory.Contains(Items.Letter).ShouldBeTrue();

        (await quest.DeleteSaveAsync("slot-1", "stale-save")).ShouldBeFalse();
        store.Saves.ContainsKey("slot-1").ShouldBeTrue();
        (await quest.DeleteSaveAsync("slot-1", info.SaveId)).ShouldBeTrue();
        (await quest.DeleteSaveAsync("slot-1", info.SaveId)).ShouldBeFalse();
        (await quest.LoadGameAsync("slot-1")).ShouldBe(QuestLoadResult.Missing);
        (await quest.ListSavesAsync()).ShouldBeEmpty();
    }

    [Fact]
    public async Task Facade_SaveLoad_RoundTripsScoreAndAwardedActionState()
    {
        var store = new InMemorySaveStore();
        var time = new ManualTimeProvider(WrittenNow);
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow, time);
        Act1TestDriver.DismissIntro(quest.Session);
        Act1TestDriver.Act(quest.Session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallWardrobe));
        quest.Session.State.Score.ShouldBe(1);

        await quest.SaveAsync("slot-1");
        quest.NewGame();
        quest.Session.State.Score.ShouldBe(0);
        (await quest.LoadAsync("slot-1")).ShouldBeTrue();

        quest.Session.State.Score.ShouldBe(1);
        Act1TestDriver.Act(quest.Session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallWardrobeDoor));
        Act1TestDriver.Act(quest.Session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallWardrobe));
        quest.Session.State.Score.ShouldBe(1);
    }

    [Fact]
    public async Task Facade_SaveLoad_RoundTripsPencilFenceDrawingFlagAndScore()
    {
        var store = new InMemorySaveStore();
        var time = new ManualTimeProvider(WrittenNow);
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow, time);
        Act1TestDriver.DismissIntro(quest.Session);
        Act1TestDriver.AcquirePencil(quest.Session);
        Act1TestDriver.CompleteAct1ToStreet(quest.Session);
        Act1TestDriver.Act(quest.Session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.StreetExitBusStop));
        Act1TestDriver.Act(
            quest.Session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BusStopFencePanel),
            tool: Items.Pencil);
        quest.Session.State.Flags.ShouldContain(Flags.BusStopFenceRightDrawn);
        quest.Session.State.Flags.ShouldNotContain(Flags.BusStopFenceLeftDrawn);
        var score = quest.Session.State.Score;
        score.ShouldBeGreaterThan(0);

        await quest.SaveAsync("slot-1");
        quest.NewGame();
        (await quest.LoadAsync("slot-1")).ShouldBeTrue();

        quest.Session.State.Flags.ShouldContain(Flags.BusStopFenceRightDrawn);
        quest.Session.State.Flags.ShouldNotContain(Flags.BusStopFenceLeftDrawn);
        quest.Session.State.Score.ShouldBe(score);
        quest.Session.State.Inventory.Contains(Items.Pencil).ShouldBeTrue();

        Act1TestDriver.Act(
            quest.Session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BusStopFenceSection),
            tool: Items.Pencil);
        quest.Session.State.Flags.ShouldContain(Flags.BusStopFenceLeftDrawn);
        var scoreAfterSecondSide = quest.Session.State.Score;
        scoreAfterSecondSide.ShouldBe(score + 10);

        Act1TestDriver.Act(
            quest.Session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BusStopFencePanel),
            tool: Items.Pencil);
        Act1TestDriver.Act(
            quest.Session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BusStopFenceSection),
            tool: Items.Pencil);
        quest.Session.State.Score.ShouldBe(scoreAfterSecondSide);
    }

    [Fact]
    public async Task Facade_SaveLoad_RoundTripsWalletMoney()
    {
        var store = new InMemorySaveStore();
        var time = new ManualTimeProvider(WrittenNow);
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow, time);
        Act1TestDriver.DismissIntro(quest.Session);
        Act1TestDriver.AcquireBagAndCloseWardrobe(quest.Session);
        Act1TestDriver.Act(quest.Session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitLiving));
        Act1TestDriver.Act(quest.Session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingWallet));
        quest.Session.State.Inventory.GetVariable(Items.Wallet, ItemVariables.WalletMoney).ShouldBe(150);

        await quest.SaveAsync("slot-1");
        quest.NewGame();
        (await quest.LoadAsync("slot-1")).ShouldBeTrue();

        quest.Session.State.Inventory.GetVariable(Items.Wallet, ItemVariables.WalletMoney).ShouldBe(150);
    }

    [Fact]
    public async Task Facade_SaveNewAsync_AllocatesNewSlotWithoutReplacingExisting()
    {
        var store = new InMemorySaveStore();
        var time = new ManualTimeProvider(WrittenNow);
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow, time);
        var first = await quest.SaveAsync("slot-1");
        var firstMetadata = store.GetMetadata("slot-1")!;
        var firstSave = store.Saves["slot-1"];
        Act1TestDriver.DismissIntro(quest.Session);
        Act1TestDriver.AcquireBagAndCloseWardrobe(quest.Session);
        time.Advance(TimeSpan.FromMinutes(1));

        var created = await quest.SaveNewAsync();

        created.SlotId.ShouldBe("slot-2");
        created.WrittenAtUtc.ShouldBe(WrittenNow.AddMinutes(1));
        created.SaveId.ShouldNotBeNullOrWhiteSpace();
        created.SaveId.ShouldNotBe(first.SaveId);
        store.GetMetadata("slot-1").ShouldBe(firstMetadata);
        store.Saves["slot-1"].ShouldBe(firstSave);
        store.Saves.ShouldContainKey("slot-2");
    }

    [Fact]
    public async Task Facade_SaveNewAsync_WhenStoreContainsHiddenSlot_SkipsItsIdentifier()
    {
        var store = new InMemorySaveStore();
        var time = new ManualTimeProvider(WrittenNow);
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow, time);
        var snapshot = quest.Session.CreateSave();
        var hidden = SaveSlotMetadata.FromSaveGame("slot-1", snapshot, WrittenNow, "hidden-save") with
        {
            WorldVersion = 999
        };
        await store.SaveAsync(hidden, snapshot);
        (await quest.ListSavesAsync()).ShouldBeEmpty();

        var created = await quest.SaveNewAsync();

        created.SlotId.ShouldBe("slot-2");
        store.GetMetadata("slot-1")!.SaveId.ShouldBe("hidden-save");
        store.Saves.ShouldContainKey("slot-2");
    }

    [Fact]
    public async Task Facade_SaveNewAsync_RetriesWhenStoreRejectsCandidateCollision()
    {
        var store = Substitute.For<ISaveStore>();
        SaveSlotMetadata? storedMetadata = null;
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<SaveSlotMetadata>>([]));
        store.SaveNewAsync(
                Arg.Is<SaveSlotMetadata>(item => item.SlotId == "slot-1"),
                Arg.Any<SaveGame>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(false));
        store.SaveNewAsync(
                Arg.Is<SaveSlotMetadata>(item => item.SlotId == "slot-2"),
                Arg.Any<SaveGame>(),
                Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                storedMetadata = call.ArgAt<SaveSlotMetadata>(0);
                return Task.FromResult(true);
            });
        var quest = new VovachkaQuest(
            store,
            Act1TestDriver.FixedNow,
            new ManualTimeProvider(WrittenNow));

        var created = await quest.SaveNewAsync();

        created.SlotId.ShouldBe("slot-2");
        storedMetadata.ShouldNotBeNull();
        storedMetadata!.SlotId.ShouldBe("slot-2");
        await store.Received(1).SaveNewAsync(
            Arg.Is<SaveSlotMetadata>(item => item.SlotId == "slot-1"),
            Arg.Any<SaveGame>(),
            Arg.Any<CancellationToken>());
        await store.Received(1).SaveNewAsync(
            Arg.Is<SaveSlotMetadata>(item => item.SlotId == "slot-2"),
            Arg.Any<SaveGame>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Facade_DefaultStartTime_UsesInjectedTimeProvider()
    {
        var store = new InMemorySaveStore();
        var time = new ManualTimeProvider(WrittenNow);
        var quest = new VovachkaQuest(store, timeProvider: time);

        quest.Session.Clock.UtcNow.ShouldBe(WrittenNow);
        var info = await quest.SaveAsync("slot-1");
        info.SavedAtUtc.ShouldBe(WrittenNow);
        info.WrittenAtUtc.ShouldBe(WrittenNow);

        time.Advance(TimeSpan.FromMinutes(1));
        quest.NewGame();
        quest.Session.Clock.UtcNow.ShouldBe(WrittenNow.AddMinutes(1));
    }

    [Fact]
    public async Task Facade_SaveAsync_StampsWriteRecencyIndependentOfSimulationClock()
    {
        var store = new InMemorySaveStore();
        var time = new ManualTimeProvider(WrittenNow);
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow, time);
        quest.Session.Update(TimeSpan.FromSeconds(60));
        var first = await quest.SaveAsync("slot-a");

        time.Advance(TimeSpan.FromMinutes(5));
        quest.NewGame();
        quest.Session.Update(TimeSpan.FromSeconds(1));
        var second = await quest.SaveAsync("slot-b");

        first.SavedAtUtc.ShouldBe(Act1TestDriver.FixedNow.AddSeconds(60));
        second.SavedAtUtc.ShouldBe(Act1TestDriver.FixedNow.AddSeconds(1));
        second.SavedAtUtc.ShouldBeLessThan(first.SavedAtUtc);
        first.WrittenAtUtc.ShouldBe(WrittenNow);
        second.WrittenAtUtc.ShouldBe(WrittenNow.AddMinutes(5));
        second.WrittenAtUtc.ShouldBeGreaterThan(first.WrittenAtUtc);
        first.SaveId.ShouldNotBe(second.SaveId);
    }

    [Fact]
    public async Task Facade_SaveAsync_WhenWriteClockDoesNotAdvance_ProducesMonotonicWrittenAtUtc()
    {
        var store = new InMemorySaveStore();
        var time = new ManualTimeProvider(WrittenNow);
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow, time);

        var first = await quest.SaveAsync("slot-a");
        var second = await quest.SaveAsync("slot-b");

        second.WrittenAtUtc.ShouldBeGreaterThan(first.WrittenAtUtc);
        second.WrittenAtUtc.ShouldBe(first.WrittenAtUtc.AddTicks(1));
        second.SaveId.ShouldNotBe(first.SaveId);
        var saves = await quest.ListSavesAsync();
        saves.Count.ShouldBe(2);
        saves.Select(save => save.SlotId).ShouldBe(["slot-a", "slot-b"], ignoreOrder: true);
    }

    [Fact]
    public async Task Facade_OverwriteSave_ChangesIdentityAndStaleDeletePreservesReplacement()
    {
        var store = new InMemorySaveStore();
        var time = new ManualTimeProvider(WrittenNow);
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow, time);
        var first = await quest.SaveAsync("slot-1");

        Act1TestDriver.DismissIntro(quest.Session);
        Act1TestDriver.AcquireBagAndCloseWardrobe(quest.Session);
        time.Advance(TimeSpan.FromMinutes(1));
        var second = await quest.SaveAsync("slot-1");

        second.SaveId.ShouldNotBe(first.SaveId);
        store.GetMetadata("slot-1")!.SaveId.ShouldBe(second.SaveId);
        (await quest.DeleteSaveAsync("slot-1", first.SaveId)).ShouldBeFalse();
        (await quest.LoadGameAsync("slot-1")).ShouldBe(QuestLoadResult.Loaded);
        quest.Session.State.Flags.ShouldContain(Flags.BagAcquired);
        (await quest.DeleteSaveAsync("slot-1", second.SaveId)).ShouldBeTrue();
        (await quest.LoadGameAsync("slot-1")).ShouldBe(QuestLoadResult.Missing);
    }

    [Fact]
    public async Task Facade_DeleteSaveAsync_LegacyOverload_DeletesCurrentSlotIdentity()
    {
        var store = new InMemorySaveStore();
        var quest = new VovachkaQuest(
            store,
            Act1TestDriver.FixedNow,
            new ManualTimeProvider(WrittenNow));
        await quest.SaveAsync("slot-1");

        var deleted = await quest.DeleteSaveAsync("slot-1");

        deleted.ShouldBeTrue();
        store.Saves.ShouldBeEmpty();
        (await quest.LoadGameAsync("slot-1")).ShouldBe(QuestLoadResult.Missing);
        (await quest.DeleteSaveAsync("missing")).ShouldBeFalse();
    }

    [Fact]
    public async Task Facade_LoadGameAsync_DistinguishesMissingFailedAndPreservesSession()
    {
        var store = new InMemorySaveStore();
        var time = new ManualTimeProvider(WrittenNow);
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow, time);
        var sessionBefore = quest.Session;
        var invalidSave = sessionBefore.CreateSave() with
        {
            FormatVersion = SaveGame.CurrentFormatVersion + 1
        };
        await store.SaveAsync(
            SaveSlotMetadata.FromSaveGame("bad-version", invalidSave, time.UtcNow, "save-bad"),
            invalidSave);

        var loadedInvalid = await quest.LoadGameAsync("bad-version");
        var loadedMissing = await quest.LoadGameAsync("missing");
        var legacyInvalid = await quest.LoadAsync("bad-version");

        loadedInvalid.ShouldBe(QuestLoadResult.Failed);
        loadedMissing.ShouldBe(QuestLoadResult.Missing);
        legacyInvalid.ShouldBeFalse();
        quest.Session.ShouldBeSameAs(sessionBefore);
        quest.Session.State.CurrentScene.ShouldBe(Scenes.HomeHall);
    }

    [Fact]
    public async Task Facade_ListSavesAsync_FiltersIncompatibleWorldsVersionsScenesAndChapters()
    {
        var store = new InMemorySaveStore();
        var time = new ManualTimeProvider(WrittenNow);
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow, time);
        var snapshot = quest.Session.CreateSave();
        var valid = SaveSlotMetadata.FromSaveGame("slot-valid", snapshot, WrittenNow, "save-valid");
        var otherWorld = valid with { SlotId = "slot-world", WorldId = "other-world", SaveId = "save-world" };
        var otherVersion = valid with { SlotId = "slot-version", WorldVersion = 2, SaveId = "save-version" };
        var unknownScene = valid with
        {
            SlotId = "slot-scene",
            Scene = new SceneId("scene.unknown"),
            SaveId = "save-scene"
        };
        var unknownChapter = valid with
        {
            SlotId = "slot-chapter",
            Chapter = new ChapterId("act9"),
            SaveId = "save-chapter"
        };
        await store.SaveAsync(valid, snapshot);
        await store.SaveAsync(otherWorld, snapshot);
        await store.SaveAsync(otherVersion, snapshot);
        await store.SaveAsync(unknownScene, snapshot);
        await store.SaveAsync(unknownChapter, snapshot);

        var listed = await quest.ListSavesAsync();

        listed.ShouldHaveSingleItem().SlotId.ShouldBe("slot-valid");
    }

    [Fact]
    public async Task Facade_LoadGameAsync_CancellationAfterAwait_LeavesSessionUnchanged()
    {
        var store = Substitute.For<ISaveStore>();
        var pending = new TaskCompletionSource<SaveGame?>(TaskCreationOptions.RunContinuationsAsynchronously);
        store.LoadAsync("slot-1", Arg.Any<CancellationToken>()).Returns(pending.Task);
        var quest = new VovachkaQuest(
            store,
            Act1TestDriver.FixedNow,
            new ManualTimeProvider(WrittenNow));
        var sessionBefore = quest.Session;
        using var source = new CancellationTokenSource();
        var loadTask = quest.LoadGameAsync("slot-1", source.Token);

        source.Cancel();
        pending.SetResult(Act1TestDriver.NewSession().CreateSave());

        await Should.ThrowAsync<OperationCanceledException>(() => loadTask);
        quest.Session.ShouldBeSameAs(sessionBefore);
    }

    [Fact]
    public async Task Facade_LoadGameAsync_SupersededByNewGame_DoesNotReplaceSession()
    {
        var store = Substitute.For<ISaveStore>();
        var pending = new TaskCompletionSource<SaveGame?>(TaskCreationOptions.RunContinuationsAsynchronously);
        store.LoadAsync("slot-1", Arg.Any<CancellationToken>()).Returns(pending.Task);
        var quest = new VovachkaQuest(
            store,
            Act1TestDriver.FixedNow,
            new ManualTimeProvider(WrittenNow));
        var loadTask = quest.LoadGameAsync("slot-1");

        var newSession = quest.NewGame();
        var savedWithBag = Act1TestDriver.NewSession().CreateSave() with
        {
            Flags = [Flags.BagAcquired]
        };
        pending.SetResult(savedWithBag);
        var result = await loadTask;

        result.ShouldBe(QuestLoadResult.Superseded);
        quest.Session.ShouldBeSameAs(newSession);
        quest.Session.State.Flags.ShouldNotContain(Flags.BagAcquired);
    }

    [Fact]
    public async Task Facade_LoadGameAsync_SupersededByNewerLoad_KeepsNewerSession()
    {
        var store = Substitute.For<ISaveStore>();
        var olderPending = new TaskCompletionSource<SaveGame?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var newerPending = new TaskCompletionSource<SaveGame?>(TaskCreationOptions.RunContinuationsAsynchronously);
        store.LoadAsync("old", Arg.Any<CancellationToken>()).Returns(olderPending.Task);
        store.LoadAsync("new", Arg.Any<CancellationToken>()).Returns(newerPending.Task);
        var quest = new VovachkaQuest(
            store,
            Act1TestDriver.FixedNow,
            new ManualTimeProvider(WrittenNow));
        var olderLoadTask = quest.LoadGameAsync("old");
        var newerLoadTask = quest.LoadGameAsync("new");
        var newerSave = Act1TestDriver.NewSession().CreateSave() with
        {
            Flags = [Flags.ToiletDone]
        };
        var olderSave = Act1TestDriver.NewSession().CreateSave() with
        {
            Flags = [Flags.BagAcquired]
        };

        newerPending.SetResult(newerSave);
        var newerResult = await newerLoadTask;
        var newerSession = quest.Session;
        olderPending.SetResult(olderSave);
        var olderResult = await olderLoadTask;

        newerResult.ShouldBe(QuestLoadResult.Loaded);
        olderResult.ShouldBe(QuestLoadResult.Superseded);
        quest.Session.ShouldBeSameAs(newerSession);
        quest.Session.State.Flags.ShouldContain(Flags.ToiletDone);
        quest.Session.State.Flags.ShouldNotContain(Flags.BagAcquired);
    }

    [Fact]
    public async Task Facade_LoadGameAsync_SupersededDuringRestore_DoesNotReplaceNewerSession()
    {
        var store = Substitute.For<ISaveStore>();
        var save = Act1TestDriver.NewSession().CreateSave() with
        {
            Flags = [Flags.BagAcquired]
        };
        store.LoadAsync("slot-1", Arg.Any<CancellationToken>()).Returns(save);
        var timeProvider = Substitute.For<TimeProvider>();
        var armed = false;
        VovachkaQuest? quest = null;
        QuestSession? newerSession = null;
        timeProvider.GetUtcNow().Returns(_ =>
        {
            if (armed)
            {
                armed = false;
                newerSession = quest!.NewGame();
            }

            return Act1TestDriver.FixedNow;
        });
        quest = new VovachkaQuest(store, null, timeProvider);
        armed = true;

        var result = await quest.LoadGameAsync("slot-1");

        result.ShouldBe(QuestLoadResult.Superseded);
        newerSession.ShouldNotBeNull();
        quest.Session.ShouldBeSameAs(newerSession);
        quest.Session.State.Flags.ShouldNotContain(Flags.BagAcquired);
    }

    [Fact]
    public void Facade_LoadContentAndNewGame_ResetToAct1Start()
    {
        var store = new InMemorySaveStore();
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow);
        Act1TestDriver.DismissIntro(quest.Session);
        Act1TestDriver.AcquireBagAndCloseWardrobe(quest.Session);
        quest.Session.State.Flags.ShouldContain(Flags.BagAcquired);

        var definition = quest.LoadContent();

        definition.WorldId.ShouldBe("vovachka");
        quest.Session.State.Flags.ShouldNotContain(Flags.BagAcquired);
        quest.Session.State.CurrentScene.ShouldBe(Scenes.HomeHall);
        Act1TestDriver.DismissIntro(quest.Session);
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
            Scenes.HomeHall,
            WrittenNow,
            "save-9");
        store.SaveAsync(Arg.Any<SaveSlotMetadata>(), Arg.Any<SaveGame>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        store.DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(true));
        store.ListAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<SaveSlotMetadata>>([metadata]));
        var quest = new VovachkaQuest(
            store,
            Act1TestDriver.FixedNow,
            new ManualTimeProvider(WrittenNow));
        using var source = new CancellationTokenSource();
        var token = source.Token;

        var info = await quest.SaveAsync("slot-9", token);
        var deleted = await quest.DeleteSaveAsync("slot-9", "save-9", token);
        var saves = await quest.ListSavesAsync(token);

        info.SlotId.ShouldBe("slot-9");
        info.WrittenAtUtc.ShouldBe(WrittenNow);
        info.SaveId.ShouldNotBeNullOrWhiteSpace();
        deleted.ShouldBeTrue();
        await store.Received(1).SaveAsync(
            Arg.Is<SaveSlotMetadata>(item =>
                item.SlotId == "slot-9" &&
                item.WrittenAtUtc == WrittenNow &&
                !string.IsNullOrWhiteSpace(item.SaveId)),
            Arg.Any<SaveGame>(),
            token);
        await store.Received(1).DeleteAsync("slot-9", "save-9", token);
        await store.Received(1).ListAsync(token);
        saves.ShouldHaveSingleItem().ChapterNameKey.ShouldBe(Texts.ChapterAct1Name);
    }

    [Fact]
    public void Snapshot_MidSequence_RestoresWaitAndCompletesLampJoke()
    {
        var world = VovachkaWorld.Create();
        var session = new QuestSession(world, new QuestClock(Act1TestDriver.FixedNow));
        Act1TestDriver.DismissIntro(session);
        session.Navigation.NavigateTo(
            Scenes.HomeBedroom,
            Spawns.HomeBedroomFromHall,
            SceneTransitionStyle.Instant,
            SceneNavigationCause.Scripted);
        session.WalkTo(new ScenePoint(146, 600));
        session.Update(TimeSpan.FromSeconds(5));

        var outcome = session.Interact(new InteractionRequest(
            Verbs.Use,
            null,
            new InteractionTarget.Hotspot(Hotspots.BedroomLampSwitch)));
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
    public void Snapshot_MidDialogue_RestoresLetterAndSingleContinueCompletes()
    {
        var world = VovachkaWorld.Create();
        var session = new QuestSession(world, new QuestClock(Act1TestDriver.FixedNow));
        Act1TestDriver.DismissIntro(session);
        Act1TestDriver.AcquireBagAndCloseWardrobe(session);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallLetter));
        session.Interact(new InteractionRequest(
            Verbs.Look,
            null,
            new InteractionTarget.InventoryItem(Items.Letter)));
        session.State.ActiveDialogue!.NodeId.ShouldBe("page");
        var save = session.CreateSave();

        var restored = new QuestSession(world, new QuestClock(Act1TestDriver.FixedNow));
        restored.Restore(save);

        restored.State.ActiveDialogue.ShouldNotBeNull();
        restored.State.ActiveDialogue!.Dialogue.ShouldBe(Dialogues.GrandfatherLetter);
        restored.State.ActiveDialogue.NodeId.ShouldBe("page");
        var outcome = restored.ContinueDialogue();
        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<DialogueEndedEvent>()
            .ShouldContain(item => item.Dialogue == Dialogues.GrandfatherLetter);
        restored.State.ActiveDialogue.ShouldBeNull();
    }

    [Fact]
    public async Task Facade_NewGameAndLoad_NewGameStartsWithLetterButLoadedSessionDoesNotReplayIt()
    {
        var store = new InMemorySaveStore();
        var time = new ManualTimeProvider(WrittenNow);
        var quest = new VovachkaQuest(store, Act1TestDriver.FixedNow, time);

        quest.Session.State.ActiveDialogue.ShouldNotBeNull();
        quest.Session.State.ActiveDialogue!.Dialogue.ShouldBe(Dialogues.GrandfatherLetter);
        Act1TestDriver.DismissIntro(quest.Session);
        await quest.SaveAsync("slot-1");

        var newSession = quest.NewGame();
        newSession.State.ActiveDialogue.ShouldNotBeNull();
        newSession.State.ActiveDialogue!.Dialogue.ShouldBe(Dialogues.GrandfatherLetter);

        var loaded = await quest.LoadGameAsync("slot-1");

        loaded.ShouldBe(QuestLoadResult.Loaded);
        quest.Session.State.ActiveDialogue.ShouldBeNull();
        quest.Session.StartupEvents.ShouldBeEmpty();
        quest.Session.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void Snapshot_MidToiletSequence_RestoresFiveSecondWaitAndCompletesReturn()
    {
        var world = VovachkaWorld.Create();
        var session = new QuestSession(world, new QuestClock(Act1TestDriver.FixedNow));
        Act1TestDriver.DismissIntro(session);
        session.EnterScene(Scenes.HomeCorridor, Spawns.HomeCorridorFromHall);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.CorridorToilet));
        session.State.Flags.ShouldContain(Flags.CorridorToiletOpen);
        var closeEvents = new List<QuestEvent>();
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.CorridorToiletDoor), events: closeEvents);
        session.State.Flags.ShouldNotContain(Flags.CorridorToiletOpen);
        closeEvents.OfType<PlaySoundEvent>().ShouldContain(item => item.Cue == AudioCues.Door);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.CorridorToilet));
        session.State.Flags.ShouldContain(Flags.CorridorToiletOpen);

        var seatOutcome = session.Interact(new InteractionRequest(
            Verbs.Use,
            null,
            new InteractionTarget.Hotspot(Hotspots.CorridorToiletSeat)));
        seatOutcome.Accepted.ShouldBeTrue();
        session.State.PendingInteraction.ShouldNotBeNull();
        session.Update(TimeSpan.FromSeconds(1));
        session.State.HeroState.Position.ShouldBe(new ScenePoint(267, 507));
        session.State.HeroState.Facing.ShouldBe(Facing.Up);
        session.State.HeroState.IsActing.ShouldBeTrue();
        session.State.ActiveSequences[Sequences.CorridorToilet].StepIndex.ShouldBe(1);
        session.State.ActiveSequences[Sequences.CorridorToilet].StepElapsed.ShouldBe(TimeSpan.FromSeconds(1));
        session.State.Flags.ShouldNotContain(Flags.ToiletDone);
        var save = session.CreateSave();

        var restored = new QuestSession(world, new QuestClock(Act1TestDriver.FixedNow));
        restored.Restore(save);

        restored.State.ActiveSequences[Sequences.CorridorToilet].StepIndex.ShouldBe(1);
        restored.State.ActiveSequences[Sequences.CorridorToilet].StepElapsed.ShouldBe(TimeSpan.FromSeconds(1));
        restored.State.HeroState.Facing.ShouldBe(Facing.Up);
        restored.State.HeroState.IsActing.ShouldBeTrue();
        var waitEvents = restored.Update(TimeSpan.FromSeconds(3));
        waitEvents.OfType<PlaySoundEvent>().ShouldNotContain(sound => sound.Cue == AudioCues.Door);
        restored.State.Flags.ShouldNotContain(Flags.ToiletDone);
        restored.Update(TimeSpan.FromSeconds(1));
        restored.State.Flags.ShouldNotContain(Flags.ToiletDone);
        restored.State.ActiveSequences.ShouldContainKey(Sequences.CorridorToilet);

        var completion = restored.Update(TimeSpan.FromSeconds(2));
        completion.OfType<PlaySoundEvent>().ShouldContain(item => item.Cue == AudioCues.Door);
        completion.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.CorridorToiletDone);
        restored.State.Flags.ShouldContain(Flags.ToiletDone);
        restored.State.Flags.ShouldNotContain(Flags.CorridorToiletOpen);
        restored.State.HeroState.IsActing.ShouldBeFalse();
        restored.State.HeroState.Position.ShouldBe(new ScenePoint(267, 627));
        restored.State.HeroState.Facing.ShouldBe(Facing.Down);
        restored.State.ActiveSequences.ShouldBeEmpty();
    }
}
