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

    private static readonly string[] IdentifierForbiddenTerms =
    [
        .. ForbiddenTerms.Where(term => term.All(character => char.IsLetterOrDigit(character) || character == '_'))
    ];

    private static readonly Regex ForbiddenTermPattern = new(
        $@"\b(?:{string.Join("|", ForbiddenTerms.Select(Regex.Escape))})\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Regex IdentifierPattern = new(
        @"[A-Za-z_][A-Za-z0-9_]*",
        RegexOptions.CultureInvariant);

    private static readonly Regex UnicodeEscapePattern = new(
        @"\\u([0-9A-Fa-f]{4})|\\U([0-9A-Fa-f]{8})",
        RegexOptions.CultureInvariant);

    [Fact]
    public void SanetQuestSources_ShouldNotContainVovachkaDomainNouns()
    {
        var repositoryRoot = ArchitectureSetup.FindRepositoryRoot();
        var engineSourceDirectory = Path.Combine(repositoryRoot, "src", "Sanet.Quest");

        Directory.Exists(engineSourceDirectory).ShouldBeTrue(
            $"Expected the engine source directory at '{engineSourceDirectory}'.");

        var sourceFiles = Directory
            .EnumerateFiles(engineSourceDirectory, "*.cs", SearchOption.AllDirectories)
            .Where(path => !IsInBuildOutput(Path.GetRelativePath(engineSourceDirectory, path)))
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToList();

        var violations = new List<string>();
        foreach (var file in sourceFiles)
        {
            var lines = File.ReadAllLines(file);
            for (var index = 0; index < lines.Length; index++)
            {
                var matches = FindForbiddenTerms(lines[index]);
                if (matches.Count > 0)
                {
                    var relativePath = Path.GetRelativePath(repositoryRoot, file);
                    violations.Add($"{relativePath}:{index + 1}: '{string.Join("', '", matches)}'");
                }
            }
        }

        violations.ShouldBeEmpty(
            "Sanet.Quest must not contain Vovachka domain vocabulary. " +
            $"Violations: {string.Join("; ", violations)}");
    }

    [Fact]
    public void FindForbiddenTerms_WhenIdentifierContainsCompoundForbiddenTerm_ReturnsViolation()
    {
        FindForbiddenTerms("public class VovachkaSession { }").ShouldContain("Vovachka");
        FindForbiddenTerms("public class MyVovachkaFoo { }").ShouldContain("Vovachka");
    }

    [Fact]
    public void FindForbiddenTerms_WhenProseContainsForbiddenWord_ReturnsViolation()
    {
        FindForbiddenTerms("// The dog barks.").ShouldContain("dog");
    }

    [Fact]
    public void FindForbiddenTerms_WhenTermIsOnlyPartOfUnrelatedWord_ReturnsEmpty()
    {
        FindForbiddenTerms("// This is dogmatic.").ShouldBeEmpty();
        FindForbiddenTerms("public class Session { }").ShouldBeEmpty();
    }

    [Fact]
    public void FindForbiddenTerms_WhenTermUsesUnicodeEscape_ReturnsViolation()
    {
        FindForbiddenTerms(@"public class \u0056ovachkaSession { }").ShouldContain("Vovachka");
        FindForbiddenTerms(@"public class \U00000056ovachkaSession { }").ShouldContain("Vovachka");
    }

    internal static IReadOnlyList<string> FindForbiddenTerms(string line)
    {
        var decodedLine = DecodeUnicodeEscapes(line);
        var matches = new List<string>();

        foreach (Match match in ForbiddenTermPattern.Matches(decodedLine))
        {
            matches.Add(match.Value);
        }

        foreach (Match identifierMatch in IdentifierPattern.Matches(decodedLine))
        {
            foreach (var token in SplitIdentifier(identifierMatch.Value))
            {
                var tokenWithoutDigits = token.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9');
                foreach (var term in IdentifierForbiddenTerms)
                {
                    if (string.Equals(token, term, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(tokenWithoutDigits, term, StringComparison.OrdinalIgnoreCase))
                    {
                        matches.Add(term);
                    }
                }
            }
        }

        return matches
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(term => term, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static string DecodeUnicodeEscapes(string line) =>
        UnicodeEscapePattern.Replace(line, match =>
        {
            var hex = match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value;
            var codePoint = Convert.ToUInt32(hex, 16);
            if (codePoint > 0x10FFFF || (codePoint >= 0xD800 && codePoint <= 0xDFFF))
            {
                return match.Value;
            }

            return char.ConvertFromUtf32((int)codePoint);
        });

    private static IEnumerable<string> SplitIdentifier(string identifier)
    {
        var start = 0;
        for (var index = 1; index < identifier.Length; index++)
        {
            var previous = identifier[index - 1];
            var current = identifier[index];
            var next = index + 1 < identifier.Length ? identifier[index + 1] : '\0';
            var isBoundary =
                current == '_' ||
                previous == '_' ||
                (!char.IsUpper(previous) && char.IsUpper(current)) ||
                (char.IsUpper(previous) && char.IsUpper(current) && char.IsLower(next));

            if (!isBoundary || identifier[start] == '_' && index == start)
            {
                continue;
            }

            if (index > start && identifier[start] != '_')
            {
                yield return identifier[start..index];
            }

            start = current == '_' ? index + 1 : index;
        }

        if (start < identifier.Length && identifier[start] != '_')
        {
            yield return identifier[start..];
        }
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
