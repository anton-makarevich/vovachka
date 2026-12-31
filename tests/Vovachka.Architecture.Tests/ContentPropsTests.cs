using System.Text.Json;
using System.Xml.Linq;

namespace Sanet.Vovachka.Architecture.Tests;

/// <summary>
/// Guards the shared MonoGame runtime content declaration against the asset manifest and
/// ensures the desktop and web heads consume the same list without duplicating it.
/// </summary>
public class ContentPropsTests
{
    private const string SharedAssetsPrefix = "$(MSBuildThisFileDirectory)../../../assets/";
    private static readonly string RepositoryRoot = ArchitectureSetup.FindRepositoryRoot();

    [Fact]
    public void SharedContentProps_DeclaresExactlyTheManifestRuntimeContent()
    {
        var assetsRoot = Path.Combine(RepositoryRoot, "assets");
        var propsPath = Path.Combine(
            RepositoryRoot,
            "src",
            "Vovachka.Monogame",
            "Vovachka.Monogame",
            "Vovachka.Monogame.Content.props");
        var propsDirectory = Path.GetDirectoryName(propsPath)
            ?? throw new InvalidOperationException($"Content props '{propsPath}' has no directory.");
        var expectedContentPaths = ReadManifestContentPaths(Path.Combine(assetsRoot, "manifest.json"))
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToList();

        var document = XDocument.Load(propsPath);
        var entries = document
            .Descendants("VovachkaRuntimeContent")
            .Select(element => ReadContentEntry(element, propsDirectory, assetsRoot))
            .OrderBy(entry => entry.ContentPath, StringComparer.Ordinal)
            .ToList();

        entries.Select(entry => entry.ContentPath).ShouldBe(expectedContentPaths);
        entries.Select(entry => entry.ContentPath)
            .Distinct(StringComparer.Ordinal)
            .Count()
            .ShouldBe(entries.Count, "The shared content list must not declare duplicate content paths.");
    }

    [Fact]
    public void MonoGameHeads_ConsumeSharedContentPropsWithoutDuplicatingTheList()
    {
        var sharedProjectPath = Path.Combine(
            RepositoryRoot,
            "src",
            "Vovachka.Monogame",
            "Vovachka.Monogame",
            "Vovachka.Monogame.csproj");
        var webProjectPath = Path.Combine(
            RepositoryRoot,
            "src",
            "Vovachka.Monogame",
            "Vovachka.Monogame.Web",
            "Vovachka.Monogame.Web.csproj");
        var sharedProject = XDocument.Load(sharedProjectPath);
        var webProject = XDocument.Load(webProjectPath);

        sharedProject.Descendants("Import")
            .Select(element => NormalizeSlashes((string?)element.Attribute("Project") ?? string.Empty))
            .ShouldContain("Vovachka.Monogame.Content.props");
        webProject.Descendants("Import")
            .Select(element => NormalizeSlashes((string?)element.Attribute("Project") ?? string.Empty))
            .ShouldContain("../Vovachka.Monogame/Vovachka.Monogame.Content.props");

        sharedProject.Descendants("Content")
            .Select(element => (string?)element.Attribute("Include") ?? string.Empty)
            .ShouldContain("@(VovachkaRuntimeContent)");
        webProject.Descendants("Content")
            .Select(element => (string?)element.Attribute("Include") ?? string.Empty)
            .ShouldContain("@(VovachkaRuntimeContent)");

        sharedProject.Descendants("VovachkaRuntimeContent").ShouldBeEmpty(
            "Shared content items are declared only in Vovachka.Monogame.Content.props.");
        webProject.Descendants("VovachkaRuntimeContent").ShouldBeEmpty(
            "The web head must not duplicate the shared runtime content list.");
    }

    private static List<string> ReadManifestContentPaths(string manifestPath)
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(manifestPath));
        var root = manifest.RootElement;
        var paths = new List<string> { "manifest.json" };
        paths.AddRange(root.GetProperty("textures")
            .EnumerateArray()
            .Select(asset => asset.GetProperty("file").GetString() ?? string.Empty));
        paths.AddRange(root.GetProperty("audio")
            .EnumerateArray()
            .Select(asset => asset.GetProperty("file").GetString() ?? string.Empty));
        return paths;
    }

    private static (string ContentPath, string FullPath) ReadContentEntry(
        XElement element,
        string propsDirectory,
        string assetsRoot)
    {
        var include = (string?)element.Attribute("Include")
            ?? throw new InvalidOperationException("A VovachkaRuntimeContent item is missing Include.");
        var contentPath = (string?)element.Attribute("ContentPath")
            ?? throw new InvalidOperationException($"VovachkaRuntimeContent item '{include}' is missing ContentPath.");
        include.Contains('\\').ShouldBeFalse("Shared content include paths must use forward slashes for Linux CI.");
        contentPath.Contains('\\').ShouldBeFalse($"ContentPath '{contentPath}' must use forward slashes.");
        include.StartsWith(SharedAssetsPrefix, StringComparison.Ordinal).ShouldBeTrue(
            $"VovachkaRuntimeContent include '{include}' must resolve through '{SharedAssetsPrefix}'.");

        var includeRelativePath = include[SharedAssetsPrefix.Length..];
        includeRelativePath.ShouldBe(contentPath);

        var assetsFromProps = Path.GetFullPath(Path.Combine(propsDirectory, "..", "..", "..", "assets"));
        var normalizedAssetsRoot = Path.GetFullPath(assetsRoot);
        assetsFromProps.ShouldBe(normalizedAssetsRoot);
        var fullPath = Path.GetFullPath(Path.Combine(assetsFromProps, includeRelativePath));
        fullPath.StartsWith(normalizedAssetsRoot + Path.DirectorySeparatorChar, StringComparison.Ordinal).ShouldBeTrue(
            $"Content '{contentPath}' must resolve under the repository assets directory.");
        File.Exists(fullPath).ShouldBeTrue($"Content '{fullPath}' declared by the shared props does not exist.");
        return (contentPath, fullPath);
    }

    private static string NormalizeSlashes(string path) => path.Replace('\\', '/');
}
