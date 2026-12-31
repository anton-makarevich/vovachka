using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Sanet.Quest.Core;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.UI.Binding;

namespace Sanet.Vovachka.Architecture.Tests;

/// <summary>
/// Validates the repository-managed Act I runtime content manifest, its stable game asset keys
/// and audio cues, and the copies emitted by the shared MonoGame renderer project.
/// </summary>
public class AssetContentTests
{
    private const string LegacyPrefix = "references/Old/Vovachka/";
    private static readonly JsonSerializerOptions ManifestJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };
    private static readonly string RepositoryRoot = ArchitectureSetup.FindRepositoryRoot();
    private static readonly string AssetsRoot = Path.Combine(RepositoryRoot, "assets");
    private static readonly AssetManifest Manifest = LoadManifest();

    [Fact]
    public void Manifest_DeclaresVersionAndProvenanceForEveryEntry()
    {
        Manifest.Version.ShouldBe(1);
        Manifest.Generator.ShouldBe("tools/assets/recover_legacy_assets.py");
        File.Exists(Path.Combine(RepositoryRoot, Manifest.Generator)).ShouldBeTrue();

        Manifest.Textures.ShouldNotBeEmpty();
        Manifest.Audio.ShouldNotBeEmpty();
        Manifest.Textures.Select(asset => asset.Key)
            .Distinct(StringComparer.Ordinal)
            .Count()
            .ShouldBe(Manifest.Textures.Count);
        Manifest.Audio.Select(asset => asset.Cue)
            .Distinct(StringComparer.Ordinal)
            .Count()
            .ShouldBe(Manifest.Audio.Count);

        foreach (var asset in Manifest.Textures)
        {
            asset.Key.ShouldNotBeNullOrWhiteSpace();
            asset.Kind.ShouldNotBeNullOrWhiteSpace();
            asset.File.ShouldNotBeNullOrWhiteSpace();
            asset.File.ShouldNotContain("..");
            Path.IsPathRooted(asset.File).ShouldBeFalse();
            asset.Width.ShouldBeGreaterThan(0);
            asset.Height.ShouldBeGreaterThan(0);
            AssertProvenance(asset.Source, asset.Conversion, asset.LegacyCopies, ["copy", "ico-to-png", "image-to-png", "generated-png", "frx-jpeg", "frx-image-to-png"]);
        }

        foreach (var asset in Manifest.Audio)
        {
            asset.Cue.ShouldNotBeNullOrWhiteSpace();
            asset.File.ShouldNotBeNullOrWhiteSpace();
            asset.File.ShouldNotContain("..");
            Path.IsPathRooted(asset.File).ShouldBeFalse();
            AssertProvenance(
                asset.Source,
                asset.Conversion,
                asset.AdditionalSources,
                ["copy", "mid-to-wav", "wav-to-pcm"]);
        }
    }

    [Fact]
    public void AssetsDirectory_ContainsOnlyManifestDeclaredFiles()
    {
        EnumerateAssetFiles(Path.Combine(AssetsRoot, "Textures"), "Textures").ShouldBe(
            Manifest.Textures.Select(asset => asset.File).OrderBy(file => file, StringComparer.Ordinal).ToList(),
            "Undeclared or conflicting files must not live in assets/Textures.");
        EnumerateAssetFiles(Path.Combine(AssetsRoot, "Audio"), "Audio").ShouldBe(
            Manifest.Audio.Select(asset => asset.File).OrderBy(file => file, StringComparer.Ordinal).ToList(),
            "Undeclared or conflicting files must not live in assets/Audio.");
    }

    [Fact]
    public void Assets_EveryDeclaredKey_ResolvesToManifestTextureAndFile()
    {
        var declaredKeys = typeof(Assets)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
            .Select(field => (string)field.GetRawConstantValue()!)
            .ToList();

        declaredKeys.ShouldNotBeEmpty();
        var texturesByKey = Manifest.Textures.ToDictionary(asset => asset.Key, StringComparer.Ordinal);
        foreach (var key in declaredKeys)
        {
            texturesByKey.TryGetValue(key, out var asset).ShouldBeTrue(
                $"Declared asset key '{key}' has no manifest entry.");
            asset.ShouldNotBeNull();
            var path = ResolveAssetFile(asset.File);
            File.Exists(path).ShouldBeTrue($"Asset key '{key}' file '{asset.File}' does not exist.");
        }

        texturesByKey.Keys.ShouldBe(declaredKeys, ignoreOrder: true);
    }

    [Fact]
    public void AudioCues_EveryDeclaredCue_ResolvesToManifestAudioAndFile()
    {
        var declaredCues = typeof(AudioCues)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.FieldType == typeof(AudioCueId))
            .Select(field => ((AudioCueId)field.GetValue(null)!).Value)
            .ToList();

        declaredCues.ShouldNotBeEmpty();
        var audioByCue = Manifest.Audio.ToDictionary(asset => asset.Cue, StringComparer.Ordinal);
        foreach (var cue in declaredCues)
        {
            audioByCue.TryGetValue(cue, out var asset).ShouldBeTrue(
                $"Declared audio cue '{cue}' has no manifest entry.");
            asset.ShouldNotBeNull();
            File.Exists(ResolveAssetFile(asset.File)).ShouldBeTrue(
                $"Audio cue '{cue}' file '{asset.File}' does not exist.");
        }

        declaredCues.ShouldContain("sfx.door");
        declaredCues.ShouldContain("sfx.item");
        declaredCues.ShouldContain("sfx.bol");
        declaredCues.ShouldContain("sfx.tual");
        declaredCues.ShouldContain("sfx.krok");
        declaredCues.ShouldContain("music.hall");
        declaredCues.ShouldContain("music.street");
        declaredCues.ShouldContain("music.failure");
        audioByCue.ShouldContainKey("sfx.krok");
    }

    [Fact]
    public void World_DeclaredVisualAssets_ResolveToManifestTextures()
    {
        var world = VovachkaWorld.Create();
        var texturesByKey = Manifest.Textures.ToDictionary(asset => asset.Key, StringComparer.Ordinal);
        var assetKeys = new List<string>();
        foreach (var scene in world.Scenes)
        {
            if (scene.BackgroundKey is not null)
            {
                assetKeys.Add(scene.BackgroundKey);
            }

            if (scene.Sprites is not null)
            {
                assetKeys.AddRange(scene.Sprites.Select(sprite => sprite.AssetKey));
            }
        }

        assetKeys.AddRange(world.Items
            .Select(item => item.IconKey)
            .OfType<string>());
        assetKeys.AddRange(world.Verbs
            .Select(verb => verb.CursorKey)
            .OfType<string>());
        assetKeys.ShouldNotBeEmpty();
        foreach (var key in assetKeys.Distinct(StringComparer.Ordinal))
        {
            texturesByKey.ShouldContainKey(key, $"World asset key '{key}' is not declared in the asset manifest.");
        }
    }

    [Fact]
    public void MonogameRenderer_DoesNotContainPlaceholderTextureFactory()
    {
        ArchitectureSetup.MonogameAssembly
            .GetType("Sanet.Vovachka.Monogame.PlaceholderTextureFactory", throwOnError: false)
            .ShouldBeNull();
    }

    [Fact]
    public void TextureAssets_AllFilesExistAndMatchDeclaredDimensions()
    {
        foreach (var asset in Manifest.Textures)
        {
            var path = ResolveAssetFile(asset.File);
            File.Exists(path).ShouldBeTrue($"Texture '{asset.Key}' is missing '{asset.File}'.");
            Path.GetFullPath(path).ShouldStartWith(Path.GetFullPath(AssetsRoot) + Path.DirectorySeparatorChar);
            ValidateTextureAsset(asset, path);
        }
    }

    [Fact]
    public void SceneBackgrounds_KeepOriginalResolutionAndAspect()
    {
        var backgrounds = Manifest.Textures
            .Where(asset => asset.Kind == "scene-background")
            .ToList();

        backgrounds.Count.ShouldBe(13);
        backgrounds.Select(asset => asset.Key).ShouldBe(
            [
                "scene.home.hall.background",
                "scene.home.bedroom.background",
                "scene.home.living.background",
                "scene.home.corridor.background",
                "scene.street.background",
                "scene.shop.exterior.background",
                "scene.pharmacy.exterior.background",
                "scene.shop.interior.background",
                "scene.pharmacy.interior.background",
                "scene.bus-stop.background",
                "scene.village.background",
                "scene.bekish.yard.background",
                "scene.grandfather.yard.background"
            ],
            ignoreOrder: true);
        foreach (var background in backgrounds)
        {
            background.Width.ShouldBe(550);
            background.Height.ShouldBe(400);
            ((double)background.Width / background.Height).ShouldBe(550d / 400d, 0.0001);
        }
    }

    [Fact]
    public void HeroFrames_CoverIdleAndFourFiveFrameWalkCycles()
    {
        var frames = Manifest.Textures
            .Where(asset => asset.Kind == "hero-frame")
            .ToList();

        frames.Count.ShouldBe(21);
        frames.Count(frame => frame.Key == "actor.hero.idle").ShouldBe(1);
        foreach (var frame in frames)
        {
            frame.Height.ShouldBe(85);
            frame.Width.ShouldBeOneOf(42, 43);
        }

        foreach (var direction in new[] { "left", "right", "up", "down" })
        {
            var prefix = $"actor.hero.walk.{direction}.";
            var cycle = frames.Where(frame => frame.Key.StartsWith(prefix, StringComparison.Ordinal)).ToList();
            cycle.Count.ShouldBe(5, $"Hero walk cycle '{direction}' must contain five frames.");
            cycle.Select(frame => frame.Key).ShouldBe(
                Enumerable.Range(1, 5).Select(index => prefix + index),
                ignoreOrder: true);
        }
    }

    [Fact]
    public void DogFrames_CoverIdleBarkApproachAndRunCycles()
    {
        var frames = Manifest.Textures
            .Where(asset => asset.Kind == "actor-frame" && asset.Key.StartsWith("actor.dog.", StringComparison.Ordinal))
            .ToList();

        frames.Count.ShouldBe(8);
        frames.Select(frame => frame.Key).ShouldBe(
            [
                "actor.dog.idle",
                "actor.dog.bark",
                "actor.dog.approach.1",
                "actor.dog.approach.2",
                "actor.dog.approach.3",
                "actor.dog.run.1",
                "actor.dog.run.2",
                "actor.dog.run.3"
            ],
            ignoreOrder: true);
        foreach (var frame in frames)
        {
            var isRun = frame.Key.StartsWith("actor.dog.run.", StringComparison.Ordinal);
            frame.Width.ShouldBe(isRun ? 109 : 33);
            frame.Height.ShouldBe(isRun ? 46 : 53);
        }
    }

    [Fact]
    public void IconsAndCursors_Are32PixelsAndConvertedFromIcons()
    {
        var itemIcons = Manifest.Textures.Where(asset => asset.Kind == "item-icon").ToList();
        itemIcons.Select(asset => asset.Key).ShouldBe(
            [
                "item.bag.icon",
                "item.letter.icon",
                "item.hammer.icon",
                "item.wallet.icon",
                "item.key.icon",
                "item.pencil.icon",
                "item.bread.icon",
                "item.baton.icon",
                "item.milk.icon",
                "item.cola.icon",
                "item.sausage.icon",
                "item.moonshine.icon",
                "item.vitamins.icon",
                "item.aspirin.icon",
                "item.sleeping-pills.icon",
                "item.stick-nails.icon"
            ],
            ignoreOrder: true);
        var cursors = Manifest.Textures.Where(asset => asset.Kind == "verb-cursor").ToList();
        cursors.Select(asset => asset.Key).ShouldBe(
            ["verb.walk.cursor", "verb.use.cursor", "verb.look.cursor"],
            ignoreOrder: true);
        var hotspotCursors = Manifest.Textures.Where(asset => asset.Kind == "hotspot-cursor").ToList();
        hotspotCursors.Select(asset => asset.Key).ShouldBe(["cursor.pipe"]);

        foreach (var icon in itemIcons.Concat(cursors).Concat(hotspotCursors))
        {
            icon.Width.ShouldBe(32);
            icon.Height.ShouldBe(32);
            icon.Conversion.ShouldBe("ico-to-png");
        }
    }

    [Fact]
    public void UiIcons_Are32PixelsAndGeneratedFromAuthoredDefinitions()
    {
        var uiIcons = Manifest.Textures.Where(asset => asset.Kind == "ui-icon").ToList();

        uiIcons.Select(asset => asset.Key).ShouldBe(
            ["ui.menu.icon", "ui.save.icon"],
            ignoreOrder: true);
        foreach (var icon in uiIcons)
        {
            icon.Width.ShouldBe(32);
            icon.Height.ShouldBe(32);
            icon.Source.ShouldBe("authored");
            icon.Conversion.ShouldBe("generated-png");
            File.Exists(ResolveAssetFile(icon.File)).ShouldBeTrue();
        }
    }

    [Fact]
    public void CursorLayoutMetadata_RecoveredCursors_MatchOpaqueArtworkBoundsAndHotspots()
    {
        var cursorAssets = Manifest.Textures
            .Where(asset => asset.Kind is "item-icon" or "verb-cursor" or "hotspot-cursor")
            .OrderBy(asset => asset.Key, StringComparer.Ordinal)
            .ToList();

        CursorLayout.Assets.Select(asset => asset.Key)
            .ShouldBe(cursorAssets.Select(asset => asset.Key), ignoreOrder: true);

        foreach (var asset in cursorAssets)
        {
            var path = Path.Combine(AssetsRoot, asset.File);
            var (width, height, rgba) = ReadPngRgba(path);
            var expectedBounds = ReadOpaqueBounds(rgba, width, height);
            var layout = CursorLayout.Resolve(asset.Key);
            layout.OpaqueBounds.ShouldBe(expectedBounds);

            var hotspotX = (int)Math.Floor(layout.Hotspot.X);
            var hotspotY = (int)Math.Floor(layout.Hotspot.Y);
            layout.OpaqueBounds.ContainsPixel(hotspotX, hotspotY).ShouldBeTrue(
                $"{asset.Key} hotspot must fall inside opaque artwork.");
            rgba[((hotspotY * width) + hotspotX) * 4 + 3].ShouldBeGreaterThan((byte)0);
        }
    }

    [Fact]
    public void SceneOverlays_ResolveExpectedFrames()
    {
        var overlays = Manifest.Textures.Where(asset => asset.Kind == "scene-overlay").ToList();
        overlays.Select(asset => asset.Key).ShouldBe(
            [
                "scene.home.hall.wardrobe-open",
                "scene.home.bedroom.lamp-on",
                "scene.home.living.door-open",
                "scene.home.corridor.toilet-open",
                "scene.street.window-left-broken",
                "scene.street.window-middle-broken",
                "scene.street.window-right-broken",
                "scene.shop.exterior.window-broken",
                "scene.shop.exterior.shop-window-broken",
                "scene.pharmacy.exterior.window-broken",
                "scene.shop.interior.window-broken",
                "scene.pharmacy.interior.window-broken",
                "scene.pharmacy.interior.cabinet-broken",
                "scene.bus-stop.bus",
                "scene.bus-stop.fence-drawing",
                "scene.village.stick",
                "scene.bekish.yard.smoke.1",
                "scene.bekish.yard.smoke.2",
                "scene.bekish.yard.smoke.3",
                "scene.grandfather.yard.grandfather",
                "scene.grandfather.yard.grandmother"
            ],
            ignoreOrder: true);
        foreach (var overlay in overlays)
        {
            overlay.Conversion.ShouldBeOneOf("copy", "frx-jpeg", "frx-image-to-png", "image-to-png");
            File.Exists(ResolveAssetFile(overlay.File)).ShouldBeTrue();
        }
    }

    [Fact]
    public void AudioAssets_AreValidMonoPcmWavAndMusicIsLoopable()
    {
        foreach (var asset in Manifest.Audio)
        {
            var path = ResolveAssetFile(asset.File);
            File.Exists(path).ShouldBeTrue($"Audio '{asset.Cue}' is missing '{asset.File}'.");
            Path.GetFullPath(path).ShouldStartWith(Path.GetFullPath(AssetsRoot) + Path.DirectorySeparatorChar);
            ValidateAudioAsset(asset, path);
        }

        var musicCues = Manifest.Audio.Where(asset => asset.Loopable).Select(asset => asset.Cue);
        musicCues.ShouldBe(["music.hall", "music.street", "music.failure", "music.village"], ignoreOrder: true);
    }

    [Fact]
    public void RendererOutput_ContainsOnlyDeclaredContentAndValidCopies()
    {
        var contentRoot = Path.Combine(AppContext.BaseDirectory, "Content");
        var outputManifest = Path.Combine(contentRoot, "manifest.json");
        File.Exists(outputManifest).ShouldBeTrue(
            "The shared renderer must copy the asset manifest to output.");
        File.ReadAllBytes(outputManifest)
            .SequenceEqual(File.ReadAllBytes(Path.Combine(AssetsRoot, "manifest.json")))
            .ShouldBeTrue("Renderer output manifest differs from the repository manifest.");

        EnumerateAssetFiles(Path.Combine(contentRoot, "Textures"), "Textures").ShouldBe(
            Manifest.Textures.Select(asset => asset.File).OrderBy(file => file, StringComparer.Ordinal).ToList(),
            "Undeclared or conflicting files must not be shipped in output Textures.");
        EnumerateAssetFiles(Path.Combine(contentRoot, "Audio"), "Audio").ShouldBe(
            Manifest.Audio.Select(asset => asset.File).OrderBy(file => file, StringComparer.Ordinal).ToList(),
            "Undeclared or conflicting files must not be shipped in output Audio.");

        foreach (var asset in Manifest.Textures)
        {
            var sourcePath = ResolveAssetFile(asset.File);
            var outputPath = Path.Combine(contentRoot, asset.File.Replace('/', Path.DirectorySeparatorChar));
            File.Exists(outputPath).ShouldBeTrue($"Renderer output is missing '{asset.File}'.");
            File.ReadAllBytes(outputPath).SequenceEqual(File.ReadAllBytes(sourcePath))
                .ShouldBeTrue($"Renderer output '{asset.File}' differs from the repository asset.");
            ValidateTextureAsset(asset, outputPath);
        }

        foreach (var asset in Manifest.Audio)
        {
            var sourcePath = ResolveAssetFile(asset.File);
            var outputPath = Path.Combine(contentRoot, asset.File.Replace('/', Path.DirectorySeparatorChar));
            File.Exists(outputPath).ShouldBeTrue($"Renderer output is missing '{asset.File}'.");
            File.ReadAllBytes(outputPath).SequenceEqual(File.ReadAllBytes(sourcePath))
                .ShouldBeTrue($"Renderer output '{asset.File}' differs from the repository asset.");
            ValidateAudioAsset(asset, outputPath);
        }
    }

    [Fact]
    public void WavValidation_AcceptsSyntheticValidPcmWav()
    {
        var bytes = BuildTestWav(data: [0, 0, 0, 0]);

        var format = ParseWavFormat(bytes, "synthetic.wav");

        format.FormatTag.ShouldBe(1);
        format.Channels.ShouldBe(1);
        format.BitsPerSample.ShouldBe(16);
        format.SampleRate.ShouldBe(11025);
        format.DataBytes.ShouldBe(4);
    }

    [Fact]
    public void WavValidation_RejectsTruncatedChunkOrRiffLength()
    {
        var bytes = BuildTestWav(data: [0, 0, 0, 0]);
        var rawTruncated = bytes[..^2];
        Should.Throw<InvalidOperationException>(() => ParseWavFormat(rawTruncated, "raw-truncated.wav"));

        var consistentLengthTruncated = bytes[..^2];
        BinaryPrimitives.WriteUInt32LittleEndian(
            consistentLengthTruncated.AsSpan(4, 4),
            (uint)(consistentLengthTruncated.Length - 8));
        Should.Throw<InvalidOperationException>(
            () => ParseWavFormat(consistentLengthTruncated, "chunk-truncated.wav"));
    }

    [Fact]
    public void WavValidation_RejectsNegativeChunkSize()
    {
        var bytes = BuildTestWav(data: [0, 0, 0, 0]);
        var dataHeader = FindChunkHeaderOffset(bytes, "data");
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(dataHeader + 4, 4), -1);

        Should.Throw<InvalidOperationException>(() => ParseWavFormat(bytes, "negative-chunk.wav"));
    }

    [Fact]
    public void WavValidation_RejectsMissingOrEmptyDataChunk()
    {
        var emptyData = BuildTestWav(data: []);
        Should.Throw<InvalidOperationException>(() => ParseWavFormat(emptyData, "empty-data.wav"));

        var missingData = BuildTestWav(includeDataChunk: false);
        Should.Throw<InvalidOperationException>(() => ParseWavFormat(missingData, "missing-data.wav"));
    }

    [Fact]
    public void WavValidation_RejectsMisalignedPcmData()
    {
        var misaligned = BuildTestWav(data: [0, 0, 0]);

        Should.Throw<InvalidOperationException>(() => ParseWavFormat(misaligned, "misaligned.wav"));
    }

    [Fact]
    public void WavValidation_RejectsNonPcmFormatTag()
    {
        var nonPcm = BuildTestWav(data: [0, 0, 0, 0], formatTag: 3);

        Should.Throw<InvalidOperationException>(() => ParseWavFormat(nonPcm, "non-pcm.wav"));
    }

    [Fact]
    public void WavValidation_RejectsExtendedFormatChunk()
    {
        var extended = BuildTestWav(data: [0, 0, 0, 0], formatChunkSize: 18);

        Should.Throw<InvalidOperationException>(() => ParseWavFormat(extended, "extended-fmt.wav"));
    }

    [Fact]
    public void WavValidation_RejectsEightBitPcm()
    {
        var eightBit = BuildTestWav(data: [0, 0], bitsPerSample: 8);

        Should.Throw<InvalidOperationException>(() => ParseWavFormat(eightBit, "eight-bit.wav"));
    }

    private static void AssertProvenance(
        string source,
        string conversion,
        IReadOnlyList<string>? legacyCopies,
        IReadOnlyList<string> allowedConversions)
    {
        allowedConversions.ShouldContain(conversion);
        if (conversion == "generated-png")
        {
            source.ShouldBe("authored");
        }
        else
        {
            source.ShouldStartWith(LegacyPrefix);
        }

        foreach (var copy in legacyCopies ?? [])
        {
            copy.ShouldStartWith(LegacyPrefix);
        }
    }

    private static AssetManifest LoadManifest()
    {
        var manifestPath = Path.Combine(AssetsRoot, "manifest.json");
        File.Exists(manifestPath).ShouldBeTrue($"Missing asset manifest at '{manifestPath}'.");
        var manifest = JsonSerializer.Deserialize<AssetManifest>(
            File.ReadAllText(manifestPath, Encoding.UTF8),
            ManifestJsonOptions);
        manifest.ShouldNotBeNull("Asset manifest could not be deserialized.");
        return manifest;
    }

    private static string ResolveAssetFile(string relativeFile) =>
        Path.Combine(AssetsRoot, relativeFile.Replace('/', Path.DirectorySeparatorChar));

    private static List<string> EnumerateAssetFiles(string directory, string prefix)
    {
        if (!Directory.Exists(directory))
        {
            return [];
        }

        return Directory
            .EnumerateFiles(directory, "*", SearchOption.AllDirectories)
            .Select(path =>
                prefix + "/" + Path.GetRelativePath(directory, path).Replace('\\', '/'))
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToList();
    }

    private static void ValidateTextureAsset(TextureAsset asset, string path)
    {
        var extension = Path.GetExtension(asset.File);
        if (asset.Conversion is "ico-to-png" or "image-to-png" or "generated-png" or "frx-image-to-png")
        {
            extension.ShouldBe(".png");
        }
        else
        {
            extension.ShouldBe(".jpg");
        }

        var (width, height) = ReadImageSize(path);
        width.ShouldBe(asset.Width, $"Texture '{asset.Key}' width does not match the manifest.");
        height.ShouldBe(asset.Height, $"Texture '{asset.Key}' height does not match the manifest.");
    }

    private static void ValidateAudioAsset(AudioAsset asset, string path)
    {
        Path.GetExtension(asset.File).ShouldBe(".wav");
        var format = ReadWavFormat(path);
        format.Channels.ShouldBe(1, $"Audio '{asset.Cue}' must be mono.");
        format.FormatTag.ShouldBe(1, $"Audio '{asset.Cue}' must be PCM.");
        format.BitsPerSample.ShouldBe(16, $"Audio '{asset.Cue}' must be 16-bit PCM.");
        format.DataBytes.ShouldBeGreaterThan(0);
        if (asset.Loopable)
        {
            asset.Conversion.ShouldBe("mid-to-wav");
            format.SampleRate.ShouldBe(11025);
        }
        else
        {
            asset.Conversion.ShouldBeOneOf("copy", "wav-to-pcm");
        }
    }

    private static (int Width, int Height, byte[] Rgba) ReadPngRgba(string path)
    {
        var bytes = File.ReadAllBytes(path);
        bytes.AsSpan(0, 8).SequenceEqual((byte[])[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A])
            .ShouldBeTrue();
        var width = 0;
        var height = 0;
        using var compressed = new MemoryStream();
        var offset = 8;
        while (offset + 12 <= bytes.Length)
        {
            var length = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(offset, 4));
            var chunkType = Encoding.ASCII.GetString(bytes, offset + 4, 4);
            var dataOffset = offset + 8;
            if (chunkType == "IHDR")
            {
                width = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(dataOffset, 4));
                height = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(dataOffset + 4, 4));
                bytes[dataOffset + 8].ShouldBe((byte)8);
                bytes[dataOffset + 9].ShouldBe((byte)6);
                bytes[dataOffset + 12].ShouldBe((byte)0);
            }
            else if (chunkType == "IDAT")
            {
                compressed.Write(bytes, dataOffset, length);
            }
            else if (chunkType == "IEND")
            {
                break;
            }

            offset = dataOffset + length + 4;
        }

        width.ShouldBeGreaterThan(0);
        height.ShouldBeGreaterThan(0);
        compressed.Position = 0;
        using var zlib = new ZLibStream(compressed, CompressionMode.Decompress);
        var stride = width * 4;
        var scanlines = new byte[height * (stride + 1)];
        zlib.ReadExactly(scanlines);
        var rgba = new byte[height * stride];
        for (var y = 0; y < height; y++)
        {
            var filter = scanlines[y * (stride + 1)];
            for (var x = 0; x < stride; x++)
            {
                var current = scanlines[(y * (stride + 1)) + 1 + x];
                var left = x >= 4 ? rgba[(y * stride) + x - 4] : (byte)0;
                var up = y > 0 ? rgba[((y - 1) * stride) + x] : (byte)0;
                var upLeft = x >= 4 && y > 0 ? rgba[((y - 1) * stride) + x - 4] : (byte)0;
                rgba[(y * stride) + x] = filter switch
                {
                    0 => current,
                    1 => (byte)(current + left),
                    2 => (byte)(current + up),
                    3 => (byte)(current + ((left + up) / 2)),
                    4 => (byte)(current + PaethPredictor(left, up, upLeft)),
                    _ => throw new InvalidOperationException($"Unsupported PNG filter {filter}.")
                };
            }
        }

        return (width, height, rgba);
    }

    private static byte PaethPredictor(byte left, byte up, byte upLeft)
    {
        var estimate = left + up - upLeft;
        var leftDistance = Math.Abs(estimate - left);
        var upDistance = Math.Abs(estimate - up);
        var upLeftDistance = Math.Abs(estimate - upLeft);
        if (leftDistance <= upDistance && leftDistance <= upLeftDistance)
        {
            return left;
        }

        return upDistance <= upLeftDistance ? up : upLeft;
    }

    private static CursorPixelBounds ReadOpaqueBounds(byte[] rgba, int width, int height)
    {
        var left = width;
        var top = height;
        var right = 0;
        var bottom = 0;
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                if (rgba[((y * width) + x) * 4 + 3] == 0)
                {
                    continue;
                }

                left = Math.Min(left, x);
                top = Math.Min(top, y);
                right = Math.Max(right, x + 1);
                bottom = Math.Max(bottom, y + 1);
            }
        }

        return new CursorPixelBounds(left, top, right, bottom);
    }

    private static (int Width, int Height) ReadImageSize(string path)
    {
        var bytes = File.ReadAllBytes(path);
        if (bytes.Length >= 24 &&
            bytes[0] == 0x89 &&
            bytes[1] == 0x50 &&
            bytes[2] == 0x4E &&
            bytes[3] == 0x47)
        {
            var width = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(16, 4));
            var height = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(20, 4));
            return (width, height);
        }

        if (bytes.Length >= 4 && bytes[0] == 0xFF && bytes[1] == 0xD8)
        {
            var index = 2;
            while (index + 9 < bytes.Length)
            {
                if (bytes[index] != 0xFF)
                {
                    index++;
                    continue;
                }

                var marker = bytes[index + 1];
                if (marker is 0xC0 or 0xC1 or 0xC2 or 0xC3)
                {
                    var height = (bytes[index + 5] << 8) | bytes[index + 6];
                    var width = (bytes[index + 7] << 8) | bytes[index + 8];
                    return (width, height);
                }

                if (marker is 0xD8 or 0xD9 || marker is >= 0xD0 and <= 0xD7)
                {
                    index += 2;
                    continue;
                }

                if (index + 4 > bytes.Length)
                {
                    break;
                }

                var length = (bytes[index + 2] << 8) | bytes[index + 3];
                if (length < 2)
                {
                    break;
                }

                index += 2 + length;
            }
        }

        throw new InvalidOperationException($"Unsupported or corrupt image file '{path}'.");
    }

    private static WavFormat ReadWavFormat(string path) =>
        ParseWavFormat(File.ReadAllBytes(path), path);

    private static WavFormat ParseWavFormat(byte[] bytes, string description)
    {
        if (bytes.Length < 12 ||
            Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF" ||
            Encoding.ASCII.GetString(bytes, 8, 4) != "WAVE")
        {
            throw new InvalidOperationException($"'{description}' is not a RIFF/WAVE file.");
        }

        var riffSize = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(4, 4));
        if ((long)riffSize + 8 != bytes.Length)
        {
            throw new InvalidOperationException($"'{description}' has an invalid RIFF size.");
        }

        var formatTag = 0;
        var channels = 0;
        var bitsPerSample = 0;
        var sampleRate = 0;
        var frameSize = 0;
        var dataBytes = 0;
        var hasFormat = false;
        var hasData = false;
        var offset = 12;
        while (offset < bytes.Length)
        {
            if (offset + 8 > bytes.Length)
            {
                throw new InvalidOperationException($"'{description}' has a truncated chunk header.");
            }

            var chunkId = Encoding.ASCII.GetString(bytes, offset, 4);
            var chunkSize = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(offset + 4, 4));
            if (chunkSize < 0)
            {
                throw new InvalidOperationException($"'{description}' has a negative chunk size.");
            }

            var dataStart = offset + 8;
            var chunkEnd = (long)dataStart + chunkSize;
            if (chunkEnd > bytes.Length)
            {
                throw new InvalidOperationException($"'{description}' has a chunk extending past end of file.");
            }

            if (chunkId == "fmt ")
            {
                if (hasFormat)
                {
                    throw new InvalidOperationException($"'{description}' has more than one fmt chunk.");
                }

                if (chunkSize != 16)
                {
                    throw new InvalidOperationException($"'{description}' must have a standard 16-byte fmt chunk.");
                }

                formatTag = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(dataStart, 2));
                channels = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(dataStart + 2, 2));
                sampleRate = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(dataStart + 4, 4));
                var blockAlign = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(dataStart + 12, 2));
                bitsPerSample = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(dataStart + 14, 2));
                if (formatTag != 1)
                {
                    throw new InvalidOperationException($"'{description}' must be PCM (format tag 1).");
                }

                if (channels <= 0 || bitsPerSample <= 0 || bitsPerSample % 8 != 0 || sampleRate <= 0)
                {
                    throw new InvalidOperationException($"'{description}' has an invalid fmt chunk.");
                }

                if (bitsPerSample != 16)
                {
                    throw new InvalidOperationException($"'{description}' must be 16-bit PCM.");
                }

                frameSize = channels * (bitsPerSample / 8);
                if (blockAlign <= 0 || blockAlign != frameSize)
                {
                    throw new InvalidOperationException($"'{description}' has an invalid block alignment.");
                }

                hasFormat = true;
            }
            else if (chunkId == "data")
            {
                if (hasData)
                {
                    throw new InvalidOperationException($"'{description}' has more than one data chunk.");
                }

                if (chunkSize <= 0)
                {
                    throw new InvalidOperationException($"'{description}' has an empty data chunk.");
                }

                dataBytes = chunkSize;
                hasData = true;
            }

            var nextOffset = chunkEnd + (chunkSize & 1);
            if (nextOffset > bytes.Length)
            {
                throw new InvalidOperationException($"'{description}' has a truncated chunk padding.");
            }

            offset = (int)nextOffset;
        }

        if (!hasFormat)
        {
            throw new InvalidOperationException($"'{description}' is missing a fmt chunk.");
        }

        if (!hasData)
        {
            throw new InvalidOperationException($"'{description}' is missing a data chunk.");
        }

        if (frameSize <= 0 || dataBytes % frameSize != 0)
        {
            throw new InvalidOperationException(
                $"'{description}' data length is not aligned to the PCM sample-frame size.");
        }

        return new WavFormat(formatTag, channels, bitsPerSample, sampleRate, dataBytes);
    }

    private static byte[] BuildTestWav(
        byte[]? data = null,
        short formatTag = 1,
        short channels = 1,
        int sampleRate = 11025,
        short bitsPerSample = 16,
        bool includeFormatChunk = true,
        bool includeDataChunk = true,
        int formatChunkSize = 16)
    {
        var chunks = new List<byte>();
        if (includeFormatChunk)
        {
            var format = new byte[formatChunkSize];
            BinaryPrimitives.WriteInt16LittleEndian(format.AsSpan(0, 2), formatTag);
            BinaryPrimitives.WriteInt16LittleEndian(format.AsSpan(2, 2), channels);
            BinaryPrimitives.WriteInt32LittleEndian(format.AsSpan(4, 4), sampleRate);
            var frameSize = channels * (bitsPerSample / 8);
            BinaryPrimitives.WriteInt32LittleEndian(format.AsSpan(8, 4), sampleRate * frameSize);
            BinaryPrimitives.WriteInt16LittleEndian(format.AsSpan(12, 2), (short)frameSize);
            BinaryPrimitives.WriteInt16LittleEndian(format.AsSpan(14, 2), bitsPerSample);
            AppendWavChunk(chunks, "fmt ", format);
        }

        if (includeDataChunk)
        {
            AppendWavChunk(chunks, "data", data ?? [0, 0, 0, 0]);
        }

        var bytes = new byte[12 + chunks.Count];
        Encoding.ASCII.GetBytes("RIFF").CopyTo(bytes, 0);
        BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(4, 4), (uint)(bytes.Length - 8));
        Encoding.ASCII.GetBytes("WAVE").CopyTo(bytes, 8);
        chunks.CopyTo(bytes, 12);
        return bytes;
    }

    private static void AppendWavChunk(List<byte> output, string chunkId, byte[] payload)
    {
        output.AddRange(Encoding.ASCII.GetBytes(chunkId));
        var size = new byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(size, payload.Length);
        output.AddRange(size);
        output.AddRange(payload);
        if ((payload.Length & 1) != 0)
        {
            output.Add(0);
        }
    }

    private static int FindChunkHeaderOffset(byte[] bytes, string chunkId)
    {
        var marker = Encoding.ASCII.GetBytes(chunkId);
        for (var index = 12; index + marker.Length <= bytes.Length; index++)
        {
            if (bytes.AsSpan(index, marker.Length).SequenceEqual(marker))
            {
                return index;
            }
        }

        throw new InvalidOperationException($"Chunk '{chunkId}' was not found.");
    }

    private sealed record AssetManifest(
        int Version,
        string Generator,
        IReadOnlyList<TextureAsset> Textures,
        IReadOnlyList<AudioAsset> Audio);

    private sealed record TextureAsset(
        string Key,
        string File,
        string Kind,
        int Width,
        int Height,
        string Source,
        string Conversion,
        IReadOnlyList<string>? LegacyCopies = null);

    private sealed record AudioAsset(
        string Cue,
        string File,
        string Source,
        string Conversion,
        bool Loopable,
        IReadOnlyList<string>? AdditionalSources = null);

    private sealed record WavFormat(
        int FormatTag,
        int Channels,
        int BitsPerSample,
        int SampleRate,
        int DataBytes);
}
