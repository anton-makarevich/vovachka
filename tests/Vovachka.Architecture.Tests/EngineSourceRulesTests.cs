using System.Text.RegularExpressions;
using Shouldly;

namespace Sanet.Vovachka.Architecture.Tests;

/// <summary>
/// Enforces the anti-corruption rule from engine-game-responsibility-split.md section 12:
/// Sanet.Quest production code must not contain Vovachka domain vocabulary.
/// </summary>
public class EngineSourceRulesTests
{
    private static readonly string[] ForbiddenTerms =
    [
        "Vovachka",
        "wardrobe",
        "dog",
        "mentor",
        "Krama",
        "Form1",
        "flag.bag.acquired",
        "Kuded",
        "intro.klm",
        "intro.fnam",
        "intro.cnum",
        "Zaho",
        "Zagr",
        "Sumk",
        "Aptek",
        "Pryp",
        "Unall"
    ];

    private static readonly Regex ForbiddenTermPattern = new(
        $@"\b(?:{string.Join("|", ForbiddenTerms.Select(Regex.Escape))})\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    [Fact]
    public void SanetQuestSources_ShouldNotContainVovachkaDomainNouns()
    {
        var repositoryRoot = FindRepositoryRoot();
        var engineSourceDirectory = Path.Combine(repositoryRoot, "src", "Sanet.Quest");

        Directory.Exists(engineSourceDirectory).ShouldBeTrue(
            $"Expected the engine source directory at '{engineSourceDirectory}'.");

        var sourceFiles = Directory
            .EnumerateFiles(engineSourceDirectory, "*.cs", SearchOption.AllDirectories)
            .Where(path => !IsInBuildOutput(path))
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToList();

        var violations = new List<string>();
        foreach (var file in sourceFiles)
        {
            var lines = File.ReadAllLines(file);
            for (var index = 0; index < lines.Length; index++)
            {
                var match = ForbiddenTermPattern.Match(lines[index]);
                if (match.Success)
                {
                    var relativePath = Path.GetRelativePath(repositoryRoot, file);
                    violations.Add($"{relativePath}:{index + 1}: '{match.Value}'");
                }
            }
        }

        violations.ShouldBeEmpty(
            "Sanet.Quest must not contain Vovachka domain vocabulary. " +
            $"Violations: {string.Join("; ", violations)}");
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Vovachka.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException(
            $"Could not locate the repository root (Vovachka.slnx) from '{AppContext.BaseDirectory}'.");
    }

    private static bool IsInBuildOutput(string path)
    {
        var segments = path.Split(
            [Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar],
            StringSplitOptions.RemoveEmptyEntries);

        return segments.Any(segment =>
            string.Equals(segment, "bin", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(segment, "obj", StringComparison.OrdinalIgnoreCase));
    }
}
