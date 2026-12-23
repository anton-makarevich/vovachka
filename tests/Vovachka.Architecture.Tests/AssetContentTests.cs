using System.Buffers.Binary;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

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
            asset.Width.ShouldBeGreaterThan(0);
            asset.Height.ShouldBeGreaterThan(0);
            AssertProvenance(asset.Source, asset.Conversion, asset.LegacyCopies, ["copy", "ico-to-png"]);
        }

        foreach (var asset in Manifest.Audio)
        {
            asset.Cue.ShouldNotBeNullOrWhiteSpace();
            asset.File.ShouldNotBeNullOrWhiteSpace();
            AssertProvenance(
                asset.Source,
                asset.Conversion,
                asset.AdditionalSources,
                ["copy", "mid-to-wav"]);
        }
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
        declaredCues.ShouldContain("music.hall");
        declaredCues.ShouldContain("music.street");
        audioByCue.ShouldContainKey("sfx.krok");
    }

    [Fact]
    public void TextureAssets_AllFilesExistAndMatchDeclaredDimensions()
    {
        foreach (var asset in Manifest.Textures)
        {
            var path = ResolveAssetFile(asset.File);
            File.Exists(path).ShouldBeTrue($"Texture '{asset.Key}' is missing '{asset.File}'.");
            Path.GetFullPath(path).ShouldStartWith(Path.GetFullPath(AssetsRoot) + Path.DirectorySeparatorChar);
            var extension = Path.GetExtension(asset.File);
            if (asset.Conversion == "ico-to-png")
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
    }

    [Fact]
    public void SceneBackgrounds_KeepOriginalResolutionAndAspect()
    {
        var backgrounds = Manifest.Textures
            .Where(asset => asset.Kind == "scene-background")
            .ToList();

        backgrounds.Count.ShouldBe(5);
        backgrounds.Select(asset => asset.Key).ShouldBe(
            [
                "scene.home.hall.background",
                "scene.home.bedroom.background",
                "scene.home.living.background",
                "scene.home.corridor.background",
                "scene.street.background"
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
    public void IconsAndCursors_Are32PixelsAndConvertedFromIcons()
    {
        var itemIcons = Manifest.Textures.Where(asset => asset.Kind == "item-icon").ToList();
        itemIcons.Select(asset => asset.Key).ShouldBe(
            [
                "item.bag.icon",
                "item.letter.icon",
                "item.hammer.icon",
                "item.wallet.icon",
                "item.key.icon"
            ],
            ignoreOrder: true);
        var cursors = Manifest.Textures.Where(asset => asset.Kind == "verb-cursor").ToList();
        cursors.Select(asset => asset.Key).ShouldBe(
            ["verb.walk.cursor", "verb.use.cursor", "verb.look.cursor"],
            ignoreOrder: true);

        foreach (var icon in itemIcons.Concat(cursors))
        {
            icon.Width.ShouldBe(32);
            icon.Height.ShouldBe(32);
            icon.Conversion.ShouldBe("ico-to-png");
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
                "scene.home.living.cabinet-open"
            ],
            ignoreOrder: true);
        foreach (var overlay in overlays)
        {
            overlay.Conversion.ShouldBe("copy");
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
            Path.GetExtension(asset.File).ShouldBe(".wav");
            var format = ReadWavFormat(path);
            format.Channels.ShouldBe(1, $"Audio '{asset.Cue}' must be mono.");
            format.FormatTag.ShouldBe(1, $"Audio '{asset.Cue}' must be PCM.");
            format.BitsPerSample.ShouldBeOneOf(8, 16);
            format.DataBytes.ShouldBeGreaterThan(0);
            if (asset.Loopable)
            {
                asset.Conversion.ShouldBe("mid-to-wav");
                format.BitsPerSample.ShouldBe(16);
                format.SampleRate.ShouldBe(11025);
            }
            else
            {
                asset.Conversion.ShouldBe("copy");
            }
        }

        var musicCues = Manifest.Audio.Where(asset => asset.Loopable).Select(asset => asset.Cue);
        musicCues.ShouldBe(["music.hall", "music.street"], ignoreOrder: true);
    }

    [Fact]
    public void RendererOutput_ContainsShippedContentCopies()
    {
        var contentRoot = Path.Combine(AppContext.BaseDirectory, "Content");
        File.Exists(Path.Combine(contentRoot, "manifest.json")).ShouldBeTrue(
            "The shared renderer must copy the asset manifest to output.");
        foreach (var file in Manifest.Textures.Select(asset => asset.File)
                     .Concat(Manifest.Audio.Select(asset => asset.File)))
        {
            var sourcePath = ResolveAssetFile(file);
            var outputPath = Path.Combine(contentRoot, file.Replace('/', Path.DirectorySeparatorChar));
            File.Exists(outputPath).ShouldBeTrue($"Renderer output is missing '{file}'.");
            File.ReadAllBytes(outputPath).SequenceEqual(File.ReadAllBytes(sourcePath))
                .ShouldBeTrue($"Renderer output '{file}' differs from the repository asset.");
        }
    }

    private static void AssertProvenance(
        string source,
        string conversion,
        IReadOnlyList<string>? legacyCopies,
        IReadOnlyList<string> allowedConversions)
    {
        source.ShouldStartWith(LegacyPrefix);
        allowedConversions.ShouldContain(conversion);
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

    private static WavFormat ReadWavFormat(string path)
    {
        var bytes = File.ReadAllBytes(path);
        if (bytes.Length < 12 ||
            Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF" ||
            Encoding.ASCII.GetString(bytes, 8, 4) != "WAVE")
        {
            throw new InvalidOperationException($"'{path}' is not a RIFF/WAVE file.");
        }

        var formatTag = 0;
        var channels = 0;
        var bitsPerSample = 0;
        var sampleRate = 0;
        var dataBytes = 0;
        var offset = 12;
        while (offset + 8 <= bytes.Length)
        {
            var chunkId = Encoding.ASCII.GetString(bytes, offset, 4);
            var chunkSize = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(offset + 4, 4));
            if (chunkId == "fmt " && offset + 24 <= bytes.Length)
            {
                formatTag = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(offset + 8, 2));
                channels = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(offset + 10, 2));
                sampleRate = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(offset + 12, 4));
                bitsPerSample = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(offset + 22, 2));
            }
            else if (chunkId == "data")
            {
                dataBytes = chunkSize;
            }

            offset += 8 + chunkSize + (chunkSize & 1);
        }

        return new WavFormat(formatTag, channels, bitsPerSample, sampleRate, dataBytes);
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
