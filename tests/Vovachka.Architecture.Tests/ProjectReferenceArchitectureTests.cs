using System.Xml.Linq;

namespace Sanet.Vovachka.Architecture.Tests;

/// <summary>
/// Checks the declared project-reference graph so unused or indirect references cannot bypass
/// the compiled-assembly rules.
/// </summary>
public class ProjectReferenceArchitectureTests
{
    private static readonly Dictionary<string, string[]> AllowedProjectReferences = new(
        StringComparer.OrdinalIgnoreCase)
    {
        ["src/Sanet.Quest/Sanet.Quest.csproj"] = [],
        ["src/Vovachka.Game/Vovachka.Game.csproj"] = ["Sanet.Quest", "Vovachka.Localization"],
        ["src/Vovachka.Localization/Vovachka.Localization.csproj"] = [],
        ["src/Vovachka.Presentation/Vovachka.Presentation.csproj"] =
            ["Sanet.Quest", "Vovachka.Game", "Vovachka.Localization"],
        ["src/Vovachka.UI/Vovachka.UI.csproj"] = ["Vovachka.Presentation", "Vovachka.Localization"],
        ["src/Vovachka.Monogame/Vovachka.Monogame/Vovachka.Monogame.csproj"] =
            ["Sanet.Quest", "Vovachka.Game", "Vovachka.Localization", "Vovachka.Presentation", "Vovachka.UI"],
        ["src/Vovachka.Monogame/Vovachka.Monogame.Desktop/Vovachka.Monogame.Desktop.csproj"] =
            ["Vovachka.Monogame"],
        ["src/Vovachka.Monogame/Vovachka.Monogame.Android/Vovachka.Monogame.Android.csproj"] =
            ["Vovachka.Monogame"],
        ["src/Vovachka.Monogame/Vovachka.Monogame.iOS/Vovachka.Monogame.iOS.csproj"] =
            ["Vovachka.Monogame"],
        ["src/Vovachka.Monogame/Vovachka.Monogame.Web/Vovachka.Monogame.Web.csproj"] =
            ["Vovachka.Monogame"],
        ["src/Vovachka.Avalonia/Vovachka.Avalonia/Vovachka.Avalonia.csproj"] =
            ["Sanet.Quest", "Vovachka.Game", "Vovachka.Localization", "Vovachka.Presentation", "Vovachka.UI"],
        ["src/Vovachka.Avalonia/Vovachka.Avalonia.Desktop/Vovachka.Avalonia.Desktop.csproj"] =
            ["Vovachka.Avalonia"],
        ["src/Vovachka.Avalonia/Vovachka.Avalonia.Android/Vovachka.Avalonia.Android.csproj"] =
            ["Vovachka.Avalonia"],
        ["src/Vovachka.Avalonia/Vovachka.Avalonia.iOS/Vovachka.Avalonia.iOS.csproj"] =
            ["Vovachka.Avalonia"],
        ["src/Vovachka.Avalonia/Vovachka.Avalonia.Browser/Vovachka.Avalonia.Browser.csproj"] =
            ["Vovachka.Avalonia"]
    };

    [Fact]
    public void DeclaredProjectReferences_ShouldMatchTheAllowedLayerGraph()
    {
        var repositoryRoot = ArchitectureSetup.FindRepositoryRoot();
        List<string> projectFiles =
        [
            .. Directory
                .EnumerateFiles(Path.Combine(repositoryRoot, "src"), "*.csproj", SearchOption.AllDirectories)
                .Select(path => NormalizeRelativePath(repositoryRoot, path))
                .OrderBy(path => path, StringComparer.Ordinal)
        ];

        projectFiles.ShouldBe(
            AllowedProjectReferences.Keys.OrderBy(path => path, StringComparer.Ordinal).ToList(),
            "Every production project must be covered by the declared project-reference rule.");

        var violations = new List<string>();
        foreach (var relativePath in projectFiles)
        {
            var projectPath = Path.Combine(repositoryRoot, relativePath);
            var allowed = AllowedProjectReferences[relativePath]
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var unexpected = ReadProjectReferences(projectPath)
                .Where(reference => !allowed.Contains(reference))
                .OrderBy(reference => reference, StringComparer.Ordinal)
                .ToList();

            if (unexpected.Count > 0)
            {
                violations.Add($"{relativePath} references {string.Join(", ", unexpected)}");
            }
        }

        violations.ShouldBeEmpty(
            "Declared project references must follow the inward-only layer graph. " +
            $"Violations: {string.Join("; ", violations)}");
    }

    private static List<string> ReadProjectReferences(string projectPath)
    {
        var projectDirectory = Path.GetDirectoryName(projectPath)
            ?? throw new InvalidOperationException($"Project '{projectPath}' has no directory.");
        var document = XDocument.Load(projectPath);

        return
        [
            .. document
                .Descendants("ProjectReference")
                .Select(element => (string?)element.Attribute("Include"))
                .Where(include => !string.IsNullOrWhiteSpace(include))
                .Select(include => Path.GetFileNameWithoutExtension(Path.GetFullPath(
                    Path.Combine(
                        projectDirectory,
                        include!.Replace('\\', Path.DirectorySeparatorChar)))))
                .OrderBy(reference => reference, StringComparer.Ordinal)
        ];
    }

    private static string NormalizeRelativePath(string repositoryRoot, string path) =>
        Path.GetRelativePath(repositoryRoot, path).Replace('\\', '/');
}
