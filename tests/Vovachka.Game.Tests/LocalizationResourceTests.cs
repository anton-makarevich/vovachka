using System.Reflection;
using Sanet.Localization;
using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Localization;

namespace Sanet.Vovachka.Game.Tests;

public class LocalizationResourceTests
{
    [Fact]
    public void Resources_DefaultLanguage_ContainsEveryDeclaredTextKey()
    {
        var assembly = typeof(LocalizationResourcesAnchor).Assembly;
        assembly.GetManifestResourceNames()
            .ShouldContain($"{LocalizationResourcesAnchor.ResourceBaseName}.resources");
        var provider = new VovachkaLocalizationResourcesProvider(
            assembly,
            LocalizationResourcesAnchor.ResourceBaseName);
        var languages = provider.GetAvailableLanguages();
        var defaultLanguage = languages.Single(language => language.IsDefault);
        defaultLanguage.Code.ShouldBe(LocalizationResourcesAnchor.DefaultLanguageCode);
        var strings = provider.GetStrings(defaultLanguage);
        var keys = typeof(Texts)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.FieldType == typeof(TextKey))
            .Select(field => ((TextKey)field.GetValue(null)!).Value)
            .OrderBy(key => key, StringComparer.Ordinal)
            .ToList();

        keys.ShouldNotBeEmpty();
        foreach (var key in keys)
        {
            strings.ContainsKey(key).ShouldBeTrue($"Missing resource key '{key}'.");
            strings[key].ShouldNotBeNullOrWhiteSpace();
        }
    }

    [Fact]
    public void Resources_EnglishLanguage_ContainsEveryDeclaredTextKey()
    {
        var provider = new VovachkaLocalizationResourcesProvider(
            typeof(LocalizationResourcesAnchor).Assembly,
            LocalizationResourcesAnchor.ResourceBaseName);
        var english = provider.GetAvailableLanguages().Single(language =>
            language.Code == LocalizationResourcesAnchor.EnglishLanguageCode);
        var strings = provider.GetStrings(english);
        var keys = typeof(Texts)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.FieldType == typeof(TextKey))
            .Select(field => ((TextKey)field.GetValue(null)!).Value)
            .ToList();

        foreach (var key in keys)
        {
            strings.ContainsKey(key).ShouldBeTrue($"Missing English resource key '{key}'.");
            strings[key].ShouldNotBeNullOrWhiteSpace();
        }
    }

    [Fact]
    public void Resources_GrandfatherLetter_ContainsFullLegacyTranslation()
    {
        var provider = new VovachkaLocalizationResourcesProvider(
            typeof(LocalizationResourcesAnchor).Assembly,
            LocalizationResourcesAnchor.ResourceBaseName);
        var defaultLanguage = provider.GetAvailableLanguages().Single(language => language.IsDefault);
        var strings = provider.GetStrings(defaultLanguage);

        var letter = strings[Texts.DocumentGrandfatherLetter.Value];
        letter.ShouldContain("бекішаву сучку");
        letter.ShouldContain("ЗАБІ");
        letter.ShouldContain("ГЭТУЮ СУКУ");
        letter.ShouldContain("Дзед і баба.");
    }

    [Fact]
    public void Resources_GrandfatherLetter_EnglishTranslationRemainsSelectable()
    {
        var provider = new VovachkaLocalizationResourcesProvider(
            typeof(LocalizationResourcesAnchor).Assembly,
            LocalizationResourcesAnchor.ResourceBaseName);
        var english = provider.GetAvailableLanguages().Single(language =>
            language.Code == LocalizationResourcesAnchor.EnglishLanguageCode);
        var strings = provider.GetStrings(english);

        var letter = strings[Texts.DocumentGrandfatherLetter.Value];
        letter.ShouldContain("Bekish");
        letter.ShouldContain("KILL THIS BITCH");
        letter.ShouldContain("Grandfather and grandmother");
    }

    [Fact]
    public void Resources_EveryTextKeyEmittedByAct1Content_Exists()
    {
        var world = VovachkaWorld.Create();
        var emitted = CollectTextKeys(world);

        emitted.ShouldNotBeEmpty();
        var provider = new VovachkaLocalizationResourcesProvider(
            typeof(LocalizationResourcesAnchor).Assembly,
            LocalizationResourcesAnchor.ResourceBaseName);
        var defaultLanguage = provider.GetAvailableLanguages().Single(language => language.IsDefault);
        var strings = provider.GetStrings(defaultLanguage);
        foreach (var key in emitted)
        {
            strings.ContainsKey(key.Value).ShouldBeTrue($"Emitted text key '{key.Value}' is missing from resources.");
        }
    }

    private static HashSet<TextKey> CollectTextKeys(QuestDefinition world)
    {
        var keys = new HashSet<TextKey>();
        CollectScenes(world, keys);
        CollectCatalog(world, keys);
        CollectRules(world, keys);
        CollectDialogues(world, keys);
        CollectSequences(world, keys);
        CollectEndings(world, keys);
        return keys;
    }

    private static void CollectScenes(QuestDefinition world, HashSet<TextKey> keys)
    {
        foreach (var scene in world.Scenes)
        {
            keys.Add(scene.Name);
            if (scene.Labels is not null)
            {
                foreach (var label in scene.Labels)
                {
                    keys.Add(label.Text);
                }
            }

            foreach (var hotspot in scene.Hotspots)
            {
                if (hotspot.Name is not null)
                {
                    keys.Add(hotspot.Name.Value);
                }
            }

            foreach (var sceneEvent in scene.Events)
            {
                CollectEffects(sceneEvent.Effects, keys);
            }
        }
    }

    private static void CollectCatalog(QuestDefinition world, HashSet<TextKey> keys)
    {
        foreach (var item in world.Items)
        {
            keys.Add(item.Name);
            keys.Add(item.Description);
            if (item.LookText is not null)
            {
                keys.Add(item.LookText.Value);
            }

            if (item.UseText is not null)
            {
                keys.Add(item.UseText.Value);
            }
        }

        foreach (var verb in world.Verbs)
        {
            keys.Add(verb.Name);
        }

        foreach (var actor in world.Actors)
        {
            keys.Add(actor.Name);
        }
    }

    private static void CollectRules(QuestDefinition world, HashSet<TextKey> keys)
    {
        foreach (var rule in world.Rules)
        {
            CollectEffects(rule.Effects, keys);
        }
    }

    private static void CollectDialogues(QuestDefinition world, HashSet<TextKey> keys)
    {
        foreach (var dialogue in world.Dialogues)
        {
            foreach (var node in dialogue.Nodes)
            {
                switch (node)
                {
                    case SayNode say:
                        keys.Add(say.Text);
                        if (say.Speaker is not null)
                        {
                            keys.Add(say.Speaker.Value);
                        }

                        if (say.ContinueText is not null)
                        {
                            keys.Add(say.ContinueText.Value);
                        }

                        break;
                    case ChoiceNode choice:
                        foreach (var option in choice.Options)
                        {
                            keys.Add(option.Text);
                            CollectEffects(option.Effects, keys);
                        }

                        break;
                    case EffectsNode effects:
                        CollectEffects(effects.Effects, keys);
                        break;
                }
            }
        }
    }

    private static void CollectSequences(QuestDefinition world, HashSet<TextKey> keys)
    {
        foreach (var sequence in world.Sequences)
        {
            foreach (var step in sequence.Steps)
            {
                switch (step)
                {
                    case ShowMessageStep message:
                        keys.Add(message.Text);
                        if (message.Speaker is not null)
                        {
                            keys.Add(message.Speaker.Value);
                        }

                        break;
                    case ApplyEffectsStep apply:
                        CollectEffects(apply.Effects, keys);
                        break;
                }
            }
        }
    }

    private static void CollectEndings(QuestDefinition world, HashSet<TextKey> keys)
    {
        foreach (var ending in world.Endings)
        {
            if (ending.TextSequence is null)
            {
                continue;
            }

            foreach (var text in ending.TextSequence)
            {
                keys.Add(text);
            }
        }
    }

    private static void CollectEffects(IReadOnlyList<IQuestEffect>? effects, HashSet<TextKey> keys)
    {
        if (effects is null)
        {
            return;
        }

        foreach (var effect in effects)
        {
            if (effect is ShowMessage message)
            {
                keys.Add(message.Text);
                if (message.Speaker is not null)
                {
                    keys.Add(message.Speaker.Value);
                }
            }
            else if (effect is Conditional conditional)
            {
                CollectEffects(conditional.ThenEffects, keys);
                CollectEffects(conditional.ElseEffects, keys);
            }
        }
    }
}
