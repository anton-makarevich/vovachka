using System.Runtime.Loader;
using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.Loader;
using Mono.Cecil;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using Assembly = System.Reflection.Assembly;
using AssemblyName = System.Reflection.AssemblyName;
using ArchModel = ArchUnitNET.Domain.Architecture;

namespace Sanet.Vovachka.Architecture.Tests;

/// <summary>
/// Loads the production assemblies once per test run and exposes the layers used by the rules.
/// </summary>
internal static class ArchitectureSetup
{
    private static readonly string[] OptionalFrameworkPrefixes =
    [
        "Avalonia",
        "MonoGame",
        "Microsoft.Xna",
        "Gum",
        "Sanet.MVVM."
    ];

    public static readonly Assembly EngineAssembly = LoadAssembly("Sanet.Quest");
    public static readonly Assembly GameAssembly = LoadAssembly("Vovachka.Game");
    public static readonly Assembly LocalizationAssembly = LoadAssembly("Vovachka.Localization");
    public static readonly Assembly PresentationAssembly = LoadAssembly("Vovachka.Presentation");
    public static readonly Assembly UiAssembly = LoadAssembly("Vovachka.UI");
    public static readonly Assembly MonogameAssembly = LoadAssembly("Vovachka.Monogame");
    public static readonly Assembly AvaloniaRendererAssembly = LoadAssembly("Vovachka.Avalonia");
    public static readonly Assembly MvvmCoreAssembly = LoadAssembly("Sanet.MVVM.Core");
    public static readonly Assembly SanetLocalizationAssembly = LoadAssembly("Sanet.Localization");

    public static readonly ArchModel Architecture = BuildArchitecture();

    public static readonly IObjectProvider<IType> EngineLayer = Types().That()
        .ResideInAssembly(EngineAssembly)
        .As("Engine (Sanet.Quest)");

    public static readonly IObjectProvider<IType> GameLayer = Types().That()
        .ResideInAssembly(GameAssembly)
        .As("Game (Vovachka.Game)");

    public static readonly IObjectProvider<IType> LocalizationLayer = Types().That()
        .ResideInAssembly(LocalizationAssembly)
        .As("Localization (Vovachka.Localization)");

    public static readonly IObjectProvider<IType> PresentationLayer = Types().That()
        .ResideInAssembly(PresentationAssembly)
        .As("Presentation (Vovachka.Presentation)");

    public static readonly IObjectProvider<IType> UiLayer = Types().That()
        .ResideInAssembly(UiAssembly)
        .As("UI (Vovachka.UI)");

    public static readonly IObjectProvider<IType> MonogameRendererLayer = Types().That()
        .ResideInAssembly(MonogameAssembly)
        .As("MonoGame renderer (Vovachka.Monogame)");

    public static readonly IObjectProvider<IType> AvaloniaRendererLayer = Types().That()
        .ResideInAssembly(AvaloniaRendererAssembly)
        .As("Avalonia renderer (Vovachka.Avalonia)");

    public static readonly IObjectProvider<IType> RendererLayer = Types().That()
        .ResideInAssembly(MonogameAssembly)
        .Or().ResideInAssembly(AvaloniaRendererAssembly)
        .As("Renderers (Vovachka.Monogame, Vovachka.Avalonia)");

    public static readonly IObjectProvider<IType> MvvmCoreLayer = Types().That()
        .ResideInAssembly(MvvmCoreAssembly)
        .As("Sanet.MVVM.Core");

    public static readonly IObjectProvider<IType> SanetLocalizationLayer = Types().That()
        .ResideInAssembly(SanetLocalizationAssembly)
        .As("Sanet.Localization");

    public static readonly IObjectProvider<IType> MvvmNonCoreLayer = Types().That()
        .ResideInAssemblyMatching("^Sanet\\.MVVM\\.(?!Core(?:,|$))")
        .As("Sanet.MVVM non-core packages");

    public static readonly IObjectProvider<IType> MvvmNavigationLayer = Types().That()
        .ResideInAssemblyMatching("^Sanet\\.MVVM\\.Navigation\\.")
        .As("Sanet.MVVM navigation packages");

    public static readonly IObjectProvider<IType> AvaloniaLayer = Types().That()
        .ResideInAssemblyMatching("^Avalonia")
        .As("Avalonia");

    public static readonly IObjectProvider<IType> MonoGameLayer = Types().That()
        .ResideInAssemblyMatching("^(?:MonoGame|Microsoft\\.Xna)")
        .As("MonoGame / XNA");

    public static readonly IObjectProvider<IType> GumLayer = Types().That()
        .ResideInAssemblyMatching("^Gum")
        .As("Gum");

    public static string FindRepositoryRoot()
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

    private static Assembly LoadAssembly(string assemblyName)
    {
        try
        {
            return Assembly.Load(new AssemblyName(assemblyName));
        }
        catch (Exception exception) when (
            exception is FileNotFoundException or FileLoadException or BadImageFormatException)
        {
            throw new InvalidOperationException(
                $"Required assembly '{assemblyName}' could not be loaded from the test output directory.",
                exception);
        }
    }

    /// <summary>
    /// Builds the architecture once per test run from copies of the production assemblies,
    /// because ArchUnitNET cannot read some compiler-emitted metadata (see
    /// <see cref="CopyForArchUnitNet"/>).
    /// </summary>
    private static ArchModel BuildArchitecture()
    {
        var stagingDirectory = Path.Combine(
            Path.GetTempPath(),
            $"vovachka-architecture-{Guid.NewGuid():N}");

        var assemblies = CollectAssemblies();
        Directory.CreateDirectory(stagingDirectory);
        try
        {
            foreach (var assembly in assemblies)
            {
                CopyForArchUnitNet(assembly, stagingDirectory);
            }

            return new ArchLoader()
                .LoadFilteredDirectory(stagingDirectory, "*.dll")
                .Build();
        }
        finally
        {
            TryDeleteStagingDirectory(stagingDirectory);
        }
    }

    private static IReadOnlyList<Assembly> CollectAssemblies()
    {
        var assemblies = new List<Assembly>
        {
            EngineAssembly,
            GameAssembly,
            LocalizationAssembly,
            PresentationAssembly,
            UiAssembly,
            MonogameAssembly,
            AvaloniaRendererAssembly,
            MvvmCoreAssembly,
            SanetLocalizationAssembly
        };

        var knownNames = assemblies
            .Select(assembly => assembly.GetName().Name)
            .OfType<string>()
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var path in Directory.EnumerateFiles(AppContext.BaseDirectory, "*.dll"))
        {
            var assemblyName = TryReadAssemblyName(path);
            if (assemblyName is null ||
                !IsOptionalFrameworkAssembly(assemblyName) ||
                !knownNames.Add(assemblyName))
            {
                continue;
            }

            assemblies.Add(AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(path)));
        }

        return assemblies;
    }

    private static string? TryReadAssemblyName(string path)
    {
        try
        {
            return AssemblyName.GetAssemblyName(path).Name;
        }
        catch (Exception exception) when (
            exception is BadImageFormatException or FileLoadException or IOException)
        {
            return null;
        }
    }

    private static bool IsOptionalFrameworkAssembly(string assemblyName) =>
        OptionalFrameworkPrefixes.Any(prefix => assemblyName.StartsWith(prefix, StringComparison.Ordinal));

    /// <summary>
    /// Best-effort clean-up: Mono.Cecil keeps the analysed modules memory-mapped until they are
    /// finalized, so deleting the staging directory can fail. A leftover directory is harmless -
    /// each run uses a fresh directory.
    /// </summary>
    private static void TryDeleteStagingDirectory(string stagingDirectory)
    {
        try
        {
            Directory.Delete(stagingDirectory, true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Files are still memory-mapped; they are removed with the temp directory later.
        }
    }

    /// <summary>
    /// Copies <paramref name="assembly"/> into the analysis staging directory. Compilers can
    /// emit members with the compiler-controlled access flag (<c>MemberAccessMask == 0</c>) that
    /// ArchUnitNET's Mono.Cecil loader rejects, so the flag is reset to <c>private</c> in the copy.
    /// Untouched assemblies are copied byte-for-byte.
    /// </summary>
    private static void CopyForArchUnitNet(Assembly assembly, string stagingDirectory)
    {
        var location = assembly.Location;
        if (string.IsNullOrEmpty(location))
        {
            throw new InvalidOperationException(
                $"Assembly '{assembly.GetName().Name}' has no file location and cannot be staged.");
        }

        var destination = Path.Combine(stagingDirectory, Path.GetFileName(location));

        using var module = ModuleDefinition.ReadModule(location);
        var needsRepair = false;
        foreach (var method in module.GetTypes().SelectMany(type => type.Methods))
        {
            if ((method.Attributes & MethodAttributes.MemberAccessMask) != 0)
            {
                continue;
            }

            method.Attributes |= MethodAttributes.Private;
            needsRepair = true;
        }

        if (needsRepair)
        {
            module.Write(destination);
            return;
        }

        File.Copy(location, destination, true);
    }
}
