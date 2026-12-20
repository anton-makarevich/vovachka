using BenchmarkDotNet.Running;
using Sanet.Vovachka.Avalonia.Benchmarks;

var benchmarkArgs = args.ToList();
// The render smoke suite is the default; --render selects it explicitly. Replace this with a
// flag-to-type switch as real UI suites land.
_ = benchmarkArgs.Remove("--render");

var benchmarkType = typeof(AvaloniaHeadlessRenderBenchmarks);

if (benchmarkArgs.Count == 0)
{
    BenchmarkRunner.Run(benchmarkType);
    return;
}

NormalizeListArgument(benchmarkArgs);

if (!HasQueryArgument(benchmarkArgs))
{
    if (HasJobArgument(benchmarkArgs) && !HasInProcessArgument(benchmarkArgs))
    {
        // A CLI job replaces the [InProcess] attribute job, and the out-of-process validator
        // does not recognise .NET 11 yet. Keep explicit job runs in-process.
        benchmarkArgs.Add("--inProcess");
    }

    if (!HasFilterArgument(benchmarkArgs))
    {
        benchmarkArgs.Insert(0, "--filter");
        benchmarkArgs.Insert(1, "*");
    }
}

BenchmarkSwitcher.FromTypes([benchmarkType]).Run(benchmarkArgs.ToArray());

static void NormalizeListArgument(List<string> benchmarkArgs)
{
    for (var index = 0; index < benchmarkArgs.Count; index++)
    {
        if (benchmarkArgs[index] != "--list")
        {
            continue;
        }

        if (index == benchmarkArgs.Count - 1 ||
            benchmarkArgs[index + 1].StartsWith("-", StringComparison.Ordinal))
        {
            benchmarkArgs.Insert(index + 1, "flat");
        }

        return;
    }
}

static bool HasQueryArgument(List<string> benchmarkArgs) =>
    benchmarkArgs.Any(argument =>
        argument is "--list" or "--help" or "-?" or "--version" or "--info");

static bool HasJobArgument(List<string> benchmarkArgs) =>
    benchmarkArgs.Any(argument =>
        argument is "--job" or "-j" ||
        argument.StartsWith("--job=", StringComparison.Ordinal) ||
        argument.StartsWith("-j=", StringComparison.Ordinal));

static bool HasInProcessArgument(List<string> benchmarkArgs) =>
    benchmarkArgs.Any(argument => argument is "--inProcess" or "-i");

static bool HasFilterArgument(List<string> benchmarkArgs) =>
    benchmarkArgs.Any(argument =>
        argument is "--filter" or "-f" ||
        argument.StartsWith("--filter=", StringComparison.Ordinal) ||
        argument.StartsWith("-f=", StringComparison.Ordinal));
