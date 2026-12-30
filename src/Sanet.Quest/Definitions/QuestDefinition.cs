using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Validation;

namespace Sanet.Quest.Definitions;

/// <summary>Immutable root of a quest world definition.</summary>
public sealed record QuestDefinition
{
    /// <summary>Stable world identifier.</summary>
    public required string WorldId { get; init; }

    /// <summary>Content format version of the world.</summary>
    public required int FormatVersion { get; init; }

    /// <summary>Chapters in story order.</summary>
    public IReadOnlyList<ChapterDefinition> Chapters { get; init; } = [];

    /// <summary>Scenes in the world.</summary>
    public IReadOnlyList<SceneDefinition> Scenes { get; init; } = [];

    /// <summary>Verbs declared by the world.</summary>
    public IReadOnlyList<VerbDefinition> Verbs { get; init; } = [];

    /// <summary>Item definitions.</summary>
    public IReadOnlyList<ItemDefinition> Items { get; init; } = [];

    /// <summary>Actor definitions.</summary>
    public IReadOnlyList<ActorDefinition> Actors { get; init; } = [];

    /// <summary>Interaction rules.</summary>
    public IReadOnlyList<QuestRule> Rules { get; init; } = [];

    /// <summary>Dialogue definitions.</summary>
    public IReadOnlyList<DialogueDefinition> Dialogues { get; init; } = [];

    /// <summary>Sequence definitions.</summary>
    public IReadOnlyList<SequenceDefinition> Sequences { get; init; } = [];

    /// <summary>Ending definitions.</summary>
    public IReadOnlyList<EndingDefinition> Endings { get; init; } = [];

    private SceneGraph? _sceneGraph;
    private QuestDefinition? _sceneGraphOwner;
    private IReadOnlyList<SceneDefinition>? _sceneGraphScenes;

    /// <summary>Navigation graph built from scene connections and cached for this immutable definition instance.</summary>
    public SceneGraph SceneGraph
    {
        get
        {
            if (_sceneGraph is null ||
                !ReferenceEquals(_sceneGraphOwner, this) ||
                !ReferenceEquals(_sceneGraphScenes, Scenes))
            {
                _sceneGraph = SceneGraph.Build(Scenes, this);
                _sceneGraphOwner = this;
                _sceneGraphScenes = Scenes;
            }

            return _sceneGraph;
        }
    }

    /// <summary>Validates this definition and returns all content errors.</summary>
    public QuestValidationResult Validate() => new QuestDefinitionValidator(this).Validate();

    /// <summary>Finds a scene by id.</summary>
    public SceneDefinition? FindScene(SceneId id) => Find(Scenes, scene => scene.Id == id);

    /// <summary>Finds a chapter by id.</summary>
    public ChapterDefinition? FindChapter(ChapterId id) => Find(Chapters, chapter => chapter.Id == id);

    /// <summary>Finds an item by id.</summary>
    public ItemDefinition? FindItem(ItemId id) => Find(Items, item => item.Id == id);

    /// <summary>Finds a verb by id.</summary>
    public VerbDefinition? FindVerb(VerbId id) => Find(Verbs, verb => verb.Id == id);

    /// <summary>Finds an actor by id.</summary>
    public ActorDefinition? FindActor(ActorId id) => Find(Actors, actor => actor.Id == id);

    /// <summary>Finds a dialogue by id.</summary>
    public DialogueDefinition? FindDialogue(DialogueId id) => Find(Dialogues, dialogue => dialogue.Id == id);

    /// <summary>Finds a sequence by id.</summary>
    public SequenceDefinition? FindSequence(SequenceId id) => Find(Sequences, sequence => sequence.Id == id);

    /// <summary>Finds an ending by id.</summary>
    public EndingDefinition? FindEnding(EndingId id) => Find(Endings, ending => ending.Id == id);

    /// <summary>Finds a hotspot by id across all scenes.</summary>
    public HotspotDefinition? FindHotspot(HotspotId id)
    {
        foreach (var scene in Scenes)
        {
            var hotspot = Find(scene.Hotspots, candidate => candidate.Id == id);
            if (hotspot is not null)
            {
                return hotspot;
            }
        }

        return null;
    }

    /// <summary>Returns whether any scene declares a sprite with the given asset key.</summary>
    internal bool HasSceneSprite(string assetKey) =>
        Scenes.Any(scene =>
            scene.Sprites is not null &&
            scene.Sprites.Any(sprite => string.Equals(sprite.AssetKey, assetKey, StringComparison.Ordinal)));

    /// <summary>Finds a spawn point by scene and id.</summary>
    public SpawnPointDefinition? FindSpawn(SceneId sceneId, SpawnId spawnId)
    {
        var scene = FindScene(sceneId);
        return scene is null ? null : Find(scene.SpawnPoints, spawn => spawn.Id == spawnId);
    }

    /// <summary>Finds a connection by id across all scenes.</summary>
    public SceneConnectionDefinition? FindConnection(SceneConnectionId id)
    {
        foreach (var scene in Scenes)
        {
            var connection = Find(scene.Connections, candidate => candidate.Id == id);
            if (connection is not null)
            {
                return connection;
            }
        }

        return null;
    }

    /// <summary>Finds a rule by id in global rules or hotspot default rule sets.</summary>
    public QuestRule? FindRule(RuleId id)
    {
        var rule = Find(Rules, candidate => candidate.Id == id);
        if (rule is not null)
        {
            return rule;
        }

        foreach (var scene in Scenes)
        {
            foreach (var hotspot in scene.Hotspots)
            {
                if (hotspot.DefaultRules is null)
                {
                    continue;
                }

                rule = Find(hotspot.DefaultRules, candidate => candidate.Id == id);
                if (rule is not null)
                {
                    return rule;
                }
            }
        }

        return null;
    }

    internal static T? Find<T>(IReadOnlyList<T> items, Func<T, bool> predicate)
        where T : class
    {
        foreach (var item in items)
        {
            if (predicate(item))
            {
                return item;
            }
        }

        return null;
    }
}
