using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Persistence;
using Sanet.Quest.Rules;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class SaveLoadAndWalkthroughTests
{
    [Fact]
    public void CreateSave_PopulatesVersionWorldAndClockMetadata()
    {
        var now = new DateTimeOffset(2026, 2, 3, 4, 5, 6, TimeSpan.Zero);
        var session = ToyWorld.CreateSession(now);

        var save = session.CreateSave();

        save.FormatVersion.ShouldBe(SaveGame.CurrentFormatVersion);
        save.WorldId.ShouldBe(ToyWorld.WorldId);
        save.WorldVersion.ShouldBe(ToyWorld.FormatVersion);
        save.SavedAtUtc.ShouldBe(now);
        save.Chapter.ShouldBe(ToyWorld.ChapterOne);
        save.Scene.ShouldBe(ToyWorld.Hall);
        save.Spawn.ShouldBe(ToyWorld.HallStart);
        save.Hero.ShouldNotBeNull();
        save.Hero!.Actor.ShouldBe(ToyWorld.Hero);
        save.Flags.ShouldContain(ToyWorld.ChapterOneStarted);
    }

    [Fact]
    public void CreateSave_WithQuickItem_RoundTripsQuickItem()
    {
        var session = ToyWorld.CreateSession();
        session.State.Inventory.Add(ToyWorld.Coin);
        session.State.RecordQuickItem(ToyWorld.Coin);

        var save = session.CreateSave();
        var restored = ToyWorld.CreateSession();
        restored.Restore(save);

        save.QuickItemId.ShouldBe(ToyWorld.Coin);
        restored.State.QuickItemId.ShouldBe(ToyWorld.Coin);
    }

    [Fact]
    public void CreateSave_WithItemVariable_RoundTripsItemVariableWithoutStoryVariable()
    {
        var variable = new VariableId("variable.toy.item.charge");
        var session = ToyWorld.CreateSession();
        session.State.Inventory.Add(ToyWorld.Coin);
        session.State.Inventory.SetVariable(ToyWorld.Coin, variable, 150);
        var save = session.CreateSave();

        var restored = ToyWorld.CreateSession();
        restored.Restore(save);

        save.Inventory.Single(item => item.Id == ToyWorld.Coin).Variables![variable].ShouldBe(150);
        restored.State.Inventory.GetVariable(ToyWorld.Coin, variable).ShouldBe(150);
        restored.State.Variables.ContainsKey(variable).ShouldBeFalse();
    }

    [Fact]
    public void CreateSave_AfterChapterTransitionWithItemVariable_RoundTripsCheckpointItemVariable()
    {
        var variable = new VariableId("variable.toy.item.charge");
        var session = ToyWorld.CreateSession();
        session.State.Inventory.Add(ToyWorld.Coin);
        session.State.Inventory.SetVariable(ToyWorld.Coin, variable, 150);

        session.Navigation.Navigate(ToyWorld.HallToYard);
        var save = session.CreateSave();
        var restored = ToyWorld.CreateSession();
        restored.Restore(save);

        save.ChapterCheckpoint.ShouldNotBeNull();
        save.ChapterCheckpoint!.Inventory.Single(item => item.Id == ToyWorld.Coin).Variables![variable].ShouldBe(150);
        restored.State.ChapterStart.ShouldNotBeNull();
        restored.State.ChapterStart!.InventoryVariables[ToyWorld.Coin][variable].ShouldBe(150);
    }

    [Fact]
    public void Restore_WhenCheckpointContainsJournal_RestoresCheckpointJournal()
    {
        var session = ToyWorld.CreateSession();
        session.State.ChapterStart.ShouldNotBeNull();
        session.State.ChapterStart!.Journal.Add(new TextKey("text.toy.journal.one"));
        session.State.ChapterStart.Journal.Add(new TextKey("text.toy.journal.two"));
        var save = session.CreateSave();

        var restored = ToyWorld.CreateSession();
        restored.Restore(save);

        restored.State.ChapterStart.ShouldNotBeNull();
        restored.State.ChapterStart!.Journal.Entries.ShouldBe(
        [
            new TextKey("text.toy.journal.one"),
            new TextKey("text.toy.journal.two")
        ]);
    }

    [Fact]
    public void Restore_MidMovement_ResumesFromSamePositionAndTarget()
    {
        var session = ToyWorld.CreateSession();
        session.WalkTo(new ScenePoint(300, 100));
        session.Update(TimeSpan.FromSeconds(0.25));
        var save = session.CreateSave();

        var restored = ToyWorld.CreateSession();
        restored.Restore(save);

        AssertStatesEquivalent(session.State, restored.State);
        restored.State.HeroState.Position.ShouldBe(new ScenePoint(150, 100));
        restored.State.HeroState.MovementTarget.ShouldBe(new ScenePoint(300, 100));
        restored.Update(TimeSpan.FromSeconds(0.25));
        restored.State.HeroState.Position.ShouldBe(new ScenePoint(200, 100));
        restored.Update(TimeSpan.FromSeconds(0.75));
        restored.State.HeroState.Position.ShouldBe(new ScenePoint(300, 100));
        restored.State.HeroState.MovementTarget.ShouldBeNull();
    }

    [Fact]
    public void Restore_MidPendingWalkThenAct_ResumesAndAppliesRuleEffectsOnArrival()
    {
        var session = ToyWorld.CreateSession();
        var started = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Chest)));
        started.Accepted.ShouldBeTrue();
        session.State.PendingInteraction.ShouldNotBeNull();
        session.State.PendingInteraction!.RuleId.ShouldBe(ToyWorld.RuleChestDefault);
        session.Update(TimeSpan.FromSeconds(0.5));
        var save = session.CreateSave();

        save.PendingInteraction.ShouldNotBeNull();
        save.PendingInteraction!.RuleId.ShouldBe(ToyWorld.RuleChestDefault);
        var restored = ToyWorld.CreateSession();
        restored.Restore(save);
        AssertStatesEquivalent(session.State, restored.State);
        restored.InputLocked.ShouldBeTrue();
        restored.State.PendingInteraction.ShouldNotBeNull();
        restored.State.PendingInteraction!.RuleId.ShouldBe(ToyWorld.RuleChestDefault);

        var arrivalEvents = restored.Update(TimeSpan.FromSeconds(2));

        arrivalEvents.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldContain(ToyWorld.TextChestDefault);
        restored.State.Inventory.Count(ToyWorld.Key).ShouldBe(1);
        restored.State.Variables[ToyWorld.Money].ShouldBe(15);
        restored.State.PendingInteraction.ShouldBeNull();
        restored.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void Restore_MidPendingImplicitConnection_ResumesAndNavigatesOnArrival()
    {
        var session = ToyWorld.CreateSession();
        var started = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Door)));
        started.Accepted.ShouldBeTrue();
        session.State.PendingInteraction.ShouldNotBeNull();
        session.State.PendingInteraction!.ConnectionId.ShouldBe(ToyWorld.HallToYard);
        session.Update(TimeSpan.FromSeconds(1));
        var save = session.CreateSave();

        save.PendingInteraction.ShouldNotBeNull();
        save.PendingInteraction!.ConnectionId.ShouldBe(ToyWorld.HallToYard);
        save.PendingInteraction.RuleId.ShouldBeNull();
        var restored = ToyWorld.CreateSession();
        restored.Restore(save);
        AssertStatesEquivalent(session.State, restored.State);

        var arrivalEvents = restored.Update(TimeSpan.FromSeconds(5));

        arrivalEvents.OfType<SceneChangedEvent>().ShouldContain(item => item.To == ToyWorld.Yard);
        restored.State.CurrentScene.ShouldBe(ToyWorld.Yard);
        restored.State.Chapter.ShouldBe(ToyWorld.ChapterTwo);
        restored.State.PendingInteraction.ShouldBeNull();
    }

    [Fact]
    public void Restore_MidSequence_ResumesStepsAndElapsedWait()
    {
        var session = ToyWorld.CreateSession();
        session.Interact(new InteractionRequest(ToyWorld.Use, null, new InteractionTarget.Hotspot(ToyWorld.MusicBox)));
        session.Update(TimeSpan.Zero);
        session.Update(TimeSpan.FromSeconds(1));
        var save = session.CreateSave();

        var restored = ToyWorld.CreateSession();
        restored.Restore(save);
        restored.State.ActiveSequences[ToyWorld.IntroSequence].StepIndex.ShouldBe(2);
        restored.State.ActiveSequences[ToyWorld.IntroSequence].StepElapsed.ShouldBe(TimeSpan.FromSeconds(1));
        var resumedEvents = restored.Update(TimeSpan.FromSeconds(1));

        resumedEvents.OfType<PlayMusicEvent>().ShouldNotBeEmpty();
        restored.State.Flags.ShouldContain(ToyWorld.SequenceDone);
        restored.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Restore_WhenSnapshotOmitsActorDefinition_RehydratesMissingActorFromDefinitionPlacement()
    {
        var session = ToyWorld.CreateSession();
        var save = session.CreateSave();
        save.Actors.ShouldContainKey(ToyWorld.Cat);
        var actorsWithoutCat = save.Actors
            .Where(entry => entry.Key != ToyWorld.Cat)
            .ToDictionary(entry => entry.Key, entry => entry.Value);

        var restored = ToyWorld.CreateSession();
        restored.Restore(save with { Actors = actorsWithoutCat });

        restored.State.Actors.ShouldContainKey(ToyWorld.Cat);
        var cat = restored.State.Actors[ToyWorld.Cat];
        cat.Scene.ShouldBe(ToyWorld.Hall);
        cat.Position.ShouldBe(new ScenePoint(610, 510));
        cat.Facing.ShouldBe(Facing.Left);
        cat.Visible.ShouldBeTrue();
    }

    [Fact]
    public void Restore_ActiveChoiceNodeWithNoAvailableOptions_EndsDialogue()
    {
        var world = ToyWorld.Create();
        var shop = world.FindDialogue(ToyWorld.ShopDialogue)!;
        var blockedShop = shop with
        {
            Nodes = shop.Nodes
                .Select(node => node is ChoiceNode choice && choice.Id == "menu"
                    ? choice with { Options = choice.Options.Where(option => option.Id == "buy").ToList() }
                    : node)
                .ToList()
        };
        var blockedWorld = world with
        {
            Dialogues = world.Dialogues
                .Select(dialogue => dialogue.Id == ToyWorld.ShopDialogue ? blockedShop : dialogue)
                .ToList()
        };
        var source = new QuestSession(
            blockedWorld,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        source.State.Variables[ToyWorld.Money] = 20;
        source.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.Actor(ToyWorld.Merchant)));
        source.ContinueDialogue();
        var save = source.CreateSave();
        var withoutFunds = new Dictionary<VariableId, int>(save.Variables)
        {
            [ToyWorld.Money] = 5
        };
        var restored = new QuestSession(
            blockedWorld,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        restored.Restore(save with { Variables = withoutFunds });

        restored.State.ActiveDialogue.ShouldBeNull();
        restored.IsBusy.ShouldBeFalse();
    }

    [Fact]
    public void Restore_MidDialogue_ResumesAtChoiceNode()
    {
        var session = ToyWorld.CreateSession();
        session.State.Variables[ToyWorld.Money] = 20;
        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.Actor(ToyWorld.Merchant)));
        session.ContinueDialogue();
        var save = session.CreateSave();

        var restored = ToyWorld.CreateSession();
        restored.Restore(save);
        restored.State.ActiveDialogue.ShouldNotBeNull();
        restored.State.ActiveDialogue!.Dialogue.ShouldBe(ToyWorld.ShopDialogue);
        restored.State.ActiveDialogue.NodeId.ShouldBe("menu");
        var buy = restored.ChooseDialogueOption("buy");
        var end = restored.ContinueDialogue();
        buy.Accepted.ShouldBeTrue();
        end.Events.OfType<DialogueEndedEvent>().ShouldNotBeEmpty();
        restored.State.Inventory.Count(ToyWorld.RawSausage).ShouldBe(1);
        restored.State.Variables[ToyWorld.Money].ShouldBe(10);
    }

    [Fact]
    public void Restore_AfterChapterChange_PreservesCheckpointAndState()
    {
        var session = ToyWorld.CreateSession();
        session.Navigation.Navigate(ToyWorld.HallToYard);
        session.State.Flags.Add(ToyWorld.Secret);
        session.State.Variables[ToyWorld.Money] = 42;
        session.State.Inventory.Add(ToyWorld.Coin, 3);
        session.State.VisitedHotspots.Add(ToyWorld.Sign);
        session.State.Score = 9;
        session.State.Journal.Add(new TextKey("text.toy.journal.entry"));
        var save = session.CreateSave();

        var restored = ToyWorld.CreateSession();
        restored.Restore(save);

        AssertStatesEquivalent(session.State, restored.State);
        restored.State.Chapter.ShouldBe(ToyWorld.ChapterTwo);
        restored.State.CurrentScene.ShouldBe(ToyWorld.Yard);
        restored.State.CurrentSpawn.ShouldBe(ToyWorld.YardGate);
        restored.State.ChapterStart.ShouldNotBeNull();
        restored.State.ChapterStart!.Chapter.ShouldBe(ToyWorld.ChapterTwo);
        restored.State.ChapterStart.Scene.ShouldBe(ToyWorld.Yard);
        restored.State.ChapterStart.Flags.ShouldContain(ToyWorld.ChapterTwoStarted);
        restored.State.Flags.ShouldContain(ToyWorld.Secret);
        restored.State.Variables[ToyWorld.Money].ShouldBe(42);
        restored.State.Inventory.Count(ToyWorld.Coin).ShouldBe(3);
        restored.State.VisitedHotspots.ShouldContain(ToyWorld.Sign);
        restored.State.Score.ShouldBe(9);
        restored.State.Journal.Entries.ShouldContain(new TextKey("text.toy.journal.entry"));
    }

    [Fact]
    public void Restore_PreservesSceneRuntimeOverridesActorsAndVisibility()
    {
        var session = ToyWorld.CreateSession();
        session.State.Flags.Add(ToyWorld.Secret);
        session.State.Actors[ToyWorld.Merchant].Visible = false;
        session.State.Actors[ToyWorld.Cat].Scene = ToyWorld.Yard;
        session.State.Actors[ToyWorld.Cat].Position = new ScenePoint(222, 333);
        session.State.Actors[ToyWorld.Cat].Facing = Facing.Up;
        session.State.HeroState.Facing = Facing.Left;
        session.State.Scenes[ToyWorld.Hall].Hotspots[ToyWorld.Hidden] = new HotspotRuntimeState
        {
            VisibleOverride = true,
            EnabledOverride = false
        };
        session.State.Scenes[ToyWorld.Hall].VisitCount = 3;
        session.State.Scenes[ToyWorld.Hall].Properties["marker"] = "value";
        var save = session.CreateSave();

        var restored = ToyWorld.CreateSession();
        restored.Restore(save);

        restored.State.Actors[ToyWorld.Merchant].Visible.ShouldBeFalse();
        restored.State.Actors[ToyWorld.Cat].Scene.ShouldBe(ToyWorld.Yard);
        restored.State.Actors[ToyWorld.Cat].Position.ShouldBe(new ScenePoint(222, 333));
        restored.State.Actors[ToyWorld.Cat].Facing.ShouldBe(Facing.Up);
        restored.State.HeroState.Facing.ShouldBe(Facing.Left);
        var hotspot = restored.State.Scenes[ToyWorld.Hall].Hotspots[ToyWorld.Hidden];
        hotspot.VisibleOverride.ShouldBe(true);
        hotspot.EnabledOverride.ShouldBe(false);
        restored.State.Scenes[ToyWorld.Hall].VisitCount.ShouldBe(3);
        restored.State.Scenes[ToyWorld.Hall].Properties["marker"].ShouldBe("value");
    }

    [Fact]
    public void Restore_LegacyFormatVersionOneSave_WithoutQuickItem_Restores()
    {
        var session = ToyWorld.CreateSession();
        var save = session.CreateSave() with { FormatVersion = 1, QuickItemId = null };
        var restored = ToyWorld.CreateSession();

        restored.Restore(save);

        restored.State.QuickItemId.ShouldBeNull();
    }

    [Fact]
    public void Restore_UnsupportedFormatVersion_ReturnsTypedErrorAndLeavesStateUnchanged()
    {
        var session = ToyWorld.CreateSession();
        var save = session.CreateSave() with { FormatVersion = SaveGame.CurrentFormatVersion + 1 };

        var exception = Should.Throw<SaveGameValidationException>(() => session.Restore(save));
        var restored = session.TryRestore(save, out var error);

        exception.ErrorCode.ShouldBe(SaveGameErrorCode.UnsupportedFormatVersion);
        restored.ShouldBeFalse();
        error.ShouldNotBeNull();
        error!.Code.ShouldBe(SaveGameErrorCode.UnsupportedFormatVersion);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
    }

    [Fact]
    public void Restore_WorldIdMismatch_ReturnsTypedErrorAndLeavesStateUnchanged()
    {
        var session = ToyWorld.CreateSession();
        var save = session.CreateSave() with { WorldId = "toy.other" };

        var exception = Should.Throw<SaveGameValidationException>(() => session.Restore(save));
        var restored = session.TryRestore(save, out var error);

        exception.ErrorCode.ShouldBe(SaveGameErrorCode.WorldMismatch);
        restored.ShouldBeFalse();
        error.ShouldNotBeNull();
        error!.Code.ShouldBe(SaveGameErrorCode.WorldMismatch);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
    }

    [Fact]
    public void Restore_UnsupportedWorldVersion_ReturnsTypedErrorAndLeavesStateUnchanged()
    {
        var session = ToyWorld.CreateSession();
        var save = session.CreateSave() with { WorldVersion = ToyWorld.FormatVersion + 1 };

        var exception = Should.Throw<SaveGameValidationException>(() => session.Restore(save));
        var restored = session.TryRestore(save, out var error);

        exception.ErrorCode.ShouldBe(SaveGameErrorCode.UnsupportedWorldVersion);
        restored.ShouldBeFalse();
        error.ShouldNotBeNull();
        error!.Code.ShouldBe(SaveGameErrorCode.UnsupportedWorldVersion);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
    }

    [Fact]
    public void Walkthrough_ToyWorld_RunsHeadlesslyEndToEnd()
    {
        var session = ToyWorld.CreateSession();

        var chestOutcome = session.Interact(new InteractionRequest(ToyWorld.Use, null, new InteractionTarget.Hotspot(ToyWorld.Chest)));
        chestOutcome.Accepted.ShouldBeTrue();
        session.Update(TimeSpan.FromSeconds(2));
        session.State.Inventory.Count(ToyWorld.Key).ShouldBe(1);
        session.State.Variables[ToyWorld.Money].ShouldBe(15);

        var unlockOutcome = session.Interact(new InteractionRequest(ToyWorld.Use, ToyWorld.Key, new InteractionTarget.Hotspot(ToyWorld.Chest)));
        unlockOutcome.Accepted.ShouldBeTrue();
        session.State.Flags.ShouldContain(ToyWorld.CellarUnlocked);
        session.State.Inventory.Contains(ToyWorld.Key).ShouldBeFalse();

        var cellarOutcome = session.Navigation.Navigate(ToyWorld.HallToCellar);
        cellarOutcome.Accepted.ShouldBeTrue();
        session.State.CurrentScene.ShouldBe(ToyWorld.Cellar);
        var returnOutcome = session.Navigation.Navigate(ToyWorld.CellarToHall);
        returnOutcome.Accepted.ShouldBeTrue();
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);

        session.Interact(new InteractionRequest(ToyWorld.Talk, null, new InteractionTarget.Actor(ToyWorld.Merchant)));
        session.ContinueDialogue();
        session.ChooseDialogueOption("buy");
        session.ContinueDialogue();
        session.State.Variables[ToyWorld.Money].ShouldBe(5);
        session.State.Inventory.Count(ToyWorld.RawSausage).ShouldBe(1);

        var musicOutcome = session.Interact(new InteractionRequest(ToyWorld.Use, null, new InteractionTarget.Hotspot(ToyWorld.MusicBox)));
        musicOutcome.PendingSequence.ShouldBe(ToyWorld.IntroSequence);
        session.Update(TimeSpan.Zero);
        session.Update(TimeSpan.FromSeconds(2));
        session.State.Flags.ShouldContain(ToyWorld.SequenceDone);
        session.State.Score.ShouldBe(5);

        var doorOutcome = session.Interact(new InteractionRequest(ToyWorld.Use, null, new InteractionTarget.Hotspot(ToyWorld.Door)));
        doorOutcome.Accepted.ShouldBeTrue();
        session.Update(TimeSpan.FromSeconds(5));
        session.State.CurrentScene.ShouldBe(ToyWorld.Yard);
        session.State.Chapter.ShouldBe(ToyWorld.ChapterTwo);
        session.State.Flags.ShouldContain(ToyWorld.ChapterTwoStarted);

        var savedAtChapter = session.CreateSave();
        var resumed = ToyWorld.CreateSession();
        resumed.Restore(savedAtChapter);
        AssertStatesEquivalent(session.State, resumed.State);

        var endingOutcome = resumed.Interact(new InteractionRequest(ToyWorld.Use, null, new InteractionTarget.Hotspot(ToyWorld.Tree)));
        endingOutcome.Accepted.ShouldBeTrue();
        endingOutcome.Events.OfType<EndGameEvent>().ShouldContain(item => item.Ending == ToyWorld.SuccessEnding);
        resumed.Status.ShouldBe(QuestStatus.Ended);
        resumed.State.Ending.ShouldBe(ToyWorld.SuccessEnding);
        resumed.InputLocked.ShouldBeFalse();
    }

    private static void AssertStatesEquivalent(QuestState expected, QuestState actual)
    {
        actual.WorldId.ShouldBe(expected.WorldId);
        actual.WorldVersion.ShouldBe(expected.WorldVersion);
        actual.Chapter.ShouldBe(expected.Chapter);
        actual.CurrentScene.ShouldBe(expected.CurrentScene);
        actual.CurrentSpawn.ShouldBe(expected.CurrentSpawn);
        actual.Hero.ShouldBe(expected.Hero);
        actual.Score.ShouldBe(expected.Score);
        actual.Ending.ShouldBe(expected.Ending);
        actual.Flags.SetEquals(expected.Flags).ShouldBeTrue();
        actual.VisitedScenes.SetEquals(expected.VisitedScenes).ShouldBeTrue();
        actual.VisitedHotspots.SetEquals(expected.VisitedHotspots).ShouldBeTrue();
        actual.Variables.ShouldBe(expected.Variables);
        actual.Inventory.Items.ShouldBe(expected.Inventory.Items);
        AssertInventoryVariablesEquivalent(expected.Inventory, actual.Inventory);
        actual.QuickItemId.ShouldBe(expected.QuickItemId);
        actual.Score.ShouldBe(expected.Score);
        AssertActorsEquivalent(expected, actual);
        AssertScenesEquivalent(expected, actual);
        AssertSequencesEquivalent(expected, actual);
        AssertDialogueEquivalent(expected, actual);
        actual.PendingInteraction.ShouldBe(expected.PendingInteraction);
        AssertCheckpointEquivalent(expected.ChapterStart, actual.ChapterStart);
        actual.Journal.Entries.ShouldBe(expected.Journal.Entries);
    }

    private static void AssertInventoryVariablesEquivalent(InventoryState expected, InventoryState actual)
    {
        foreach (var item in expected.Items.Keys)
        {
            var expectedVariables = expected.GetVariables(item)
                .OrderBy(entry => entry.Key.Value, StringComparer.Ordinal)
                .Select(entry => (entry.Key, entry.Value))
                .ToList();
            var actualVariables = actual.GetVariables(item)
                .OrderBy(entry => entry.Key.Value, StringComparer.Ordinal)
                .Select(entry => (entry.Key, entry.Value))
                .ToList();
            actualVariables.ShouldBe(expectedVariables);
        }
    }

    private static void AssertActorsEquivalent(QuestState expected, QuestState actual)
    {
        actual.Actors.Keys.OrderBy(id => id.Value).ShouldBe(expected.Actors.Keys.OrderBy(id => id.Value));
        foreach (var entry in expected.Actors)
        {
            var actualActor = actual.Actors[entry.Key];
            actualActor.Scene.ShouldBe(entry.Value.Scene);
            actualActor.Position.ShouldBe(entry.Value.Position);
            actualActor.Facing.ShouldBe(entry.Value.Facing);
            actualActor.Visible.ShouldBe(entry.Value.Visible);
            actualActor.MovementTarget.ShouldBe(entry.Value.MovementTarget);
        }
    }

    private static void AssertScenesEquivalent(QuestState expected, QuestState actual)
    {
        actual.Scenes.Keys.OrderBy(id => id.Value).ShouldBe(expected.Scenes.Keys.OrderBy(id => id.Value));
        foreach (var entry in expected.Scenes)
        {
            var actualScene = actual.Scenes[entry.Key];
            actualScene.VisitCount.ShouldBe(entry.Value.VisitCount);
            actualScene.Properties.ShouldBe(entry.Value.Properties);
            actualScene.Hotspots.Keys.OrderBy(id => id.Value).ShouldBe(entry.Value.Hotspots.Keys.OrderBy(id => id.Value));
            foreach (var hotspot in entry.Value.Hotspots)
            {
                actualScene.Hotspots[hotspot.Key].VisibleOverride.ShouldBe(hotspot.Value.VisibleOverride);
                actualScene.Hotspots[hotspot.Key].EnabledOverride.ShouldBe(hotspot.Value.EnabledOverride);
            }
        }
    }

    private static void AssertSequencesEquivalent(QuestState expected, QuestState actual)
    {
        actual.ActiveSequences.Keys.OrderBy(id => id.Value).ShouldBe(expected.ActiveSequences.Keys.OrderBy(id => id.Value));
        foreach (var entry in expected.ActiveSequences)
        {
            var actualSequence = actual.ActiveSequences[entry.Key];
            actualSequence.StepIndex.ShouldBe(entry.Value.StepIndex);
            actualSequence.Scope.ShouldBe(entry.Value.Scope);
            actualSequence.OriginScene.ShouldBe(entry.Value.OriginScene);
            actualSequence.StepElapsed.ShouldBe(entry.Value.StepElapsed);
            actualSequence.StartOrder.ShouldBe(entry.Value.StartOrder);
            actualSequence.WaitingForDialogue.ShouldBe(entry.Value.WaitingForDialogue);
        }
    }

    private static void AssertDialogueEquivalent(QuestState expected, QuestState actual)
    {
        if (expected.ActiveDialogue is null)
        {
            actual.ActiveDialogue.ShouldBeNull();
            return;
        }

        actual.ActiveDialogue.ShouldNotBeNull();
        actual.ActiveDialogue!.Dialogue.ShouldBe(expected.ActiveDialogue.Dialogue);
        actual.ActiveDialogue.NodeId.ShouldBe(expected.ActiveDialogue.NodeId);
    }

    private static void AssertCheckpointEquivalent(ChapterCheckpoint? expected, ChapterCheckpoint? actual)
    {
        if (expected is null)
        {
            actual.ShouldBeNull();
            return;
        }

        actual.ShouldNotBeNull();
        actual!.Chapter.ShouldBe(expected.Chapter);
        actual.Scene.ShouldBe(expected.Scene);
        actual.Spawn.ShouldBe(expected.Spawn);
        actual.Hero.ShouldBe(expected.Hero);
        actual.Score.ShouldBe(expected.Score);
        actual.Flags.SetEquals(expected.Flags).ShouldBeTrue();
        actual.VisitedScenes.SetEquals(expected.VisitedScenes).ShouldBeTrue();
        actual.VisitedHotspots.SetEquals(expected.VisitedHotspots).ShouldBeTrue();
        actual.Variables.ShouldBe(expected.Variables);
        actual.Inventory.ShouldBe(expected.Inventory);
        actual.InventoryVariables.Keys.OrderBy(id => id.Value).ShouldBe(
            expected.InventoryVariables.Keys.OrderBy(id => id.Value));
        foreach (var entry in expected.InventoryVariables)
        {
            actual.InventoryVariables[entry.Key].ShouldBe(entry.Value);
        }

        actual.Journal.Entries.ShouldBe(expected.Journal.Entries);
        actual.Actors.Keys.OrderBy(id => id.Value).ShouldBe(expected.Actors.Keys.OrderBy(id => id.Value));
        foreach (var entry in expected.Actors)
        {
            actual.Actors[entry.Key].Position.ShouldBe(entry.Value.Position);
            actual.Actors[entry.Key].Visible.ShouldBe(entry.Value.Visible);
        }
    }
}
