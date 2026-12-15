---
name: sanet-mvvm
description: "Use this skill whenever working in Vovachka on Sanet.MVVM code: creating or editing view models, commands, presentation state, navigation, modal/action dialogs, DI registration, or lifecycle handling (AttachHandlers / DetachHandlers). Triggers include touching src/Vovachka.Presentation, wiring view models into a MonoGame/Gum or Avalonia host, binding Gum UI to view models, passing data between screens, composing child view models, managing reactive subscriptions, or opening URLs/emails through IExternalNavigationService. Consult this skill even for seemingly small ViewModel or command changes — the framework and Vovachka's layer boundaries have specific patterns that must be followed."
metadata:
  author: Anton Makarevich
  version: "1.2"
  framework: Sanet.MVVM
  platform: Vovachka (Gum/MonoGame primary, Avalonia optional)
---
# Sanet.MVVM – Agent Reference

Lightweight MVVM framework used by Vovachka's platform-neutral presentation layer. The
framework's packages include:

`Sanet.MVVM.Core` · `Sanet.MVVM.Navigation.Avalonia` ·
`Sanet.MVVM.Views.Avalonia` · `Sanet.MVVM.DI.Avalonia` ·
`Sanet.MVVM.ExternalNavigation.Desktop` · `Sanet.MVVM.ExternalNavigation.Android` ·
`Sanet.MVVM.ExternalNavigation.iOS` · `Sanet.MVVM.ExternalNavigation.Browser`

## Vovachka constraints (read first)

- `Vovachka.Presentation` references **only `Sanet.MVVM.Core`** (currently 1.7.3) and must
  stay platform-neutral. Do not add Avalonia, Gum, or MonoGame packages there, including
  Avalonia-specific Sanet.MVVM packages (`Sanet.MVVM.Navigation.Avalonia`,
  `Sanet.MVVM.Views.Avalonia`, `Sanet.MVVM.DI.Avalonia`, `Sanet.MVVM.ExternalNavigation.*`).
- ViewModels, commands, and UI state live in `src/Vovachka.Presentation/` under the
  `Sanet.Vovachka.Presentation` namespace. Follow `AGENTS.md`: one public type per file
  named after the type, file-scoped namespaces, nullable reference types enabled, inject
  collaborators, avoid work in constructors, and keep public contracts documented with XML
  documentation.
- `Vovachka.UI` (Gum) holds layout and bindings only. It binds to view model properties and
  commands, must not contain game rules, and never mutates engine state directly.
- Hosts (`src/Vovachka.Monogame/*`, `src/Vovachka.Avalonia/*`) are composition roots and
  platform adapters only. Wire DI, navigation services, and platform-specific services in
  the shared renderer/host projects; keep business logic out. The shared
  `Vovachka.<Renderer>` projects are bootstrap/composition projects and are not unit-tested.
- `Sanet.Quest` must not know about MVVM. `Vovachka.Game` must not reference UI, Gum,
  MonoGame, or Avalonia. Dependencies point inward only:
  `Hosts -> UI -> Presentation -> Game -> Engine`.
- `Sanet.MVVM.Core` provides base classes and contracts, but no DI container and no
  navigation implementation. The MonoGame/Gum host is primary; the Avalonia host is optional
  and secondary. Only the Avalonia projects may use Avalonia-specific Sanet.MVVM packages.
- Before adding view models or navigation, consult the Sanet.MVVM source and docs in the
  sibling checkout `../Sanet.Mvvm` when it is present (upstream:
  https://github.com/anton-makarevich/Sanet.MVVM) and the installed `Sanet.MVVM.Core` README.
- Test presentation logic in `tests/Vovachka.Presentation.Tests` with xUnit.net v3 +
  Shouldly + NSubstitute (see `tests/AGENTS.md` and the `generate-unit-tests` skill). Do not
  test framework or third-party behaviour.

---

## Quick Decision Tree

Before writing any code, pick the right path:

| Task | Go to |
|---|---|
| New screen / ViewModel | §3 ViewModel + §4 UI + §5 Registration |
| Navigate to existing screen | §6 Navigation |
| Modal / popup dialog (with or without a return value) | §7 Modal Dialogs |
| Simple yes/no action dialog | §8 Action Dialogs |
| First-time app setup | §1 Bootstrap + §2 DI |
| Pass data to the next screen | §6 → Data Passing |
| Subscriptions / observables | §9 Lifecycle Patterns |
| Child VM (no navigation) | §9 → Child ViewModels |
| Open URL / email in external app | §12 External Navigation |

---

## §1 — App Bootstrap

`Vovachka.Presentation` never bootstraps a UI framework. Each host owns bootstrap:

- **MonoGame/Gum hosts (primary):** the shared `Vovachka.Monogame` project is the
  composition/bootstrap layer. Build the service provider there, register view models and
  services, provide an `INavigationService` implementation suitable for Gum screens, and
  pass view models to `Vovachka.UI`. Keep Gum/MonoGame types out of Presentation.
- **Avalonia host (optional, when adopted):** the shared `Vovachka.Avalonia` project may use
  the Avalonia integration packages. Keep this code in the Avalonia renderer/head projects.

```csharp
// Avalonia host only — Program.cs (once the optional Avalonia integration is adopted)
AppBuilder.Configure<App>()
    .UsePlatformDetect()
    .UseDependencyInjection(services =>
    {
        services.RegisterAppServices();
        services.RegisterViewModels();
    })
    .StartWithClassicDesktopLifetime(args);

// App.axaml.cs — OnFrameworkInitializationCompleted
if (Resources[AppBuilderExtensions.ServiceCollectionResourceKey]
        is not IServiceCollection services)
    throw new Exception("Services not initialized");

var sp = services.BuildServiceProvider();

if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
{
    var navService = sp.GetRequiredService<INavigationService>();
    RegisterViews(navService);              // see §5
    var mainVm = sp.GetRequiredService<MainViewModel>();
    await navService.NavigateToViewModelAsync(mainVm);
}
// Mobile / single-view: ISingleViewApplicationLifetime + SingleViewNavigationService
```

---

## §2 — Dependency Injection

**Rules:**
- `INavigationService` → **singleton**, constructed with the lifetime object and the service provider.
- ViewModels → **transient** (fresh state on every `GetNewViewModel<T>()` call).
- Shared services (repositories, settings, etc.) → **singleton**.
- `IExternalNavigationService` → **singleton**, registered in a platform head with the
  matching platform-specific extension method when that package is referenced.

```csharp
// Desktop head (Avalonia example; MonoGame/Gum host supplies its own adapter)
services.AddSingleton<INavigationService>(sp =>
{
    var lifetime = sp.GetRequiredService<IClassicDesktopStyleApplicationLifetime>();
    return new NavigationService(lifetime, sp);
});

// Single-view head (mobile / browser)
services.AddSingleton<INavigationService>(sp =>
{
    var lifetime = sp.GetRequiredService<ISingleViewApplicationLifetime>();
    var wrapper = new ContentControl();
    return new SingleViewNavigationService(lifetime, wrapper, sp);
});

// ViewModels — always transient
services.AddTransient<MainViewModel>();
services.AddTransient<DetailViewModel>();
services.AddTransient<FilterViewModel>();

// Domain services — singleton
services.AddSingleton<IGameService, GameService>();

// External navigation — platform-specific singleton (host projects only)
services.AddDesktopExternalNavigation();    // Desktop
services.AddAndroidExternalNavigation();   // Android
services.AddIosExternalNavigation();       // iOS
services.AddBrowserExternalNavigation();   // Browser (WASM)
```

---

## §3 — ViewModels

Inherit from `BaseViewModel`. **Do not** start work in the constructor. View models must not
reference Gum, MonoGame, or Avalonia, and must not mutate engine state directly.

```csharp
namespace Sanet.Vovachka.Presentation.ViewModels;

public sealed class RoomViewModel : BaseViewModel
{
    private readonly IGameService _gameService;
    private string _title = string.Empty;
    private string? _selectedId;
    private CancellationTokenSource? _cts;

    // ── Properties ────────────────────────────────────────────────────
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);   // raises PropertyChanged
    }

    // ── Commands ───────────────────────────────────────────────────────
    public ICommand GoToDetailCommand { get; }

    public RoomViewModel(IGameService gameService)
    {
        _gameService = gameService;
        GoToDetailCommand = new AsyncCommand(GoToDetail);  // AsyncAwaitBestPractices.MVVM
    }

    // ── Lifecycle ──────────────────────────────────────────────────────
    public override void AttachHandlers()   // view attached to visual tree
    {
        base.AttachHandlers();
        _cts = new CancellationTokenSource();
        LoadDataAsync(_cts.Token).SafeFireAndForget();
        _gameService.SomethingChanged += OnSomethingChanged;
    }

    public override void DetachHandlers()   // view detached
    {
        _cts?.Cancel();
        _gameService.SomethingChanged -= OnSomethingChanged;
        base.DetachHandlers();
    }

    // ── Navigation helper ──────────────────────────────────────────────
    private async Task GoToDetail()
    {
        var vm = NavigationService.GetNewViewModel<DetailViewModel>()
            ?? throw new InvalidOperationException("DetailViewModel not registered");
        vm.ItemId = _selectedId;
        await NavigationService.NavigateToViewModelAsync(vm);
    }
}
```

**Provided by `BaseViewModel`:**

| Member | Purpose |
|---|---|
| `NavigationService` | Lazy `INavigationService`; throws if not injected |
| `SetNavigationService(INavigationService)` | Injects the navigation service (required for VMs not navigated to through the framework, e.g. modal VMs created with `new`) |
| `IsBusy` | Bindable busy flag |
| `ExpectsResult` | Set by framework for modal VMs |
| `BackCommand` | Calls `NavigateBackAsync` |
| `CloseAsync(result)` | Closes the view, fires `OnResult` |
| `SetProperty(ref field, value)` | Property + change notification |
| `NotifyPropertyChanged(nameof(X))` | Manual single-prop notification |
| `NotifyAllPropertiesChanged()` | Refresh all bindings |

---

## §4 — UI binding

### Gum UI (primary)

`Vovachka.UI` uses Gum and contains layout and bindings only. Bind Gum controls to view model
properties and commands; do not put game rules or direct engine mutation in the UI layer.

- Call `AttachHandlers()` when a screen/component is shown and `DetachHandlers()` when it is
  hidden or released, so subscriptions and cancellations are cleaned up.
- Keep Gum/MonoGame types and APIs out of `Vovachka.Presentation`; consume view models
  through their platform-neutral properties and `ICommand`s.
- Gum UI must never bypass view models to change engine state.

### Avalonia views (optional host)

The `BaseView<TViewModel>` integration lives in `Sanet.MVVM.Views.Avalonia`, which belongs in
the Avalonia projects only — never in `Vovachka.Presentation`.

```csharp
// MyView.axaml.cs
public partial class MyView : BaseView<MyViewModel>
{
    public MyView() => InitializeComponent();

    // Optional — called once after ViewModel is assigned (DataContext already set)
    protected override void OnViewModelSet()
    {
        // safe to access ViewModel here
    }
}
```

The Avalonia framework automatically calls `AttachHandlers()` / `DetachHandlers()` on
visual-tree events — no manual wiring needed there.

---

## §5 — View Registration

Every ViewModel–View pair **must** be registered with the navigation implementation. Do this
after building the service provider, before the first navigation, in the host composition
root. (For a Gum/MonoGame host, register with the host's `INavigationService` implementation.)

```csharp
void RegisterViews(INavigationService nav)
{
    nav.RegisterViews(typeof(MainView),     typeof(MainViewModel));
    nav.RegisterViews(typeof(DetailView),   typeof(DetailViewModel));
    nav.RegisterViews(typeof(FilterView),   typeof(FilterViewModel));
    nav.RegisterViews(typeof(SettingsView), typeof(SettingsViewModel));

    // Responsive / platform variants
    if (IsMobile())
        nav.RegisterViews(typeof(DetailViewNarrow), typeof(DetailViewModel));
    else
        nav.RegisterViews(typeof(DetailViewWide),   typeof(DetailViewModel));
}
```

> ⚠️ Missing registration → runtime exception on first navigation to that VM.

---

## §6 — Navigation

```csharp
// ── Forward (fresh state) ──────────────────────────────────────────────
var vm = NavigationService.GetNewViewModel<DetailViewModel>()
    ?? throw new InvalidOperationException("DetailViewModel not registered");
vm.ItemId = selectedId;          // pass data via properties before navigating
await NavigationService.NavigateToViewModelAsync(vm);

// ── Forward (reuse existing state) ────────────────────────────────────
var vm = NavigationService.GetViewModel<SharedViewModel>();
await NavigationService.NavigateToViewModelAsync(vm);

// ── Back ───────────────────────────────────────────────────────────────
await NavigationService.NavigateBackAsync();

// ── Root ───────────────────────────────────────────────────────────────
await NavigationService.NavigateToRootAsync();

// ── Check registration ─────────────────────────────────────────────────
bool ok = NavigationService.HasViewModel<SomeViewModel>();
```

**Data-passing patterns:**

```csharp
// 1. Property injection (preferred for simple values)
vm.Item = selectedItem;
await NavigationService.NavigateToViewModelAsync(vm);

// 2. Initialize method (preferred for multiple / complex args)
vm.Initialize(game, reason);
await NavigationService.NavigateToViewModelAsync(vm);
```

---

## §7 — Modal Dialogs (Overlay / Popup Style)

Use `ShowViewModelForResultAsync` whenever you need a **modal overlay** — whether or not the
dialog returns a value. The overlay is rendered via OverlayLayer with a semi-transparent
backdrop and is **not** pushed onto the back stack.

### 7a — Modal without a return value

When you just need to show a popup and don't need data back, implement `IResultProvider<bool>` (or any throwaway type) and resolve it on close:

```csharp
public class InfoDialogViewModel : BaseViewModel, IResultProvider<bool>
{
    private readonly TaskCompletionSource<bool> _tcs = new();

    public Task<bool> GetResultAsync() => _tcs.Task;

    public async Task Close()
    {
        _tcs.SetResult(true);   // value is ignored by caller
        await CloseAsync();
    }
}

// ── Caller ────────────────────────────────────────────────────────────
var vm = NavigationService.GetViewModel<InfoDialogViewModel>();
await NavigationService.ShowViewModelForResultAsync<InfoDialogViewModel, bool>(vm);
// execution continues here after the user closes the dialog
```

### 7b — Modal with a typed return value

When the dialog must hand data back to the caller, use a meaningful result type:

```csharp
public class FilterViewModel : BaseViewModel, IResultProvider<FilterCriteria?>
{
    private readonly TaskCompletionSource<FilterCriteria?> _tcs = new();

    public Task<FilterCriteria?> GetResultAsync() => _tcs.Task;

    public async Task Apply()
    {
        _tcs.SetResult(BuildCriteria());
        await CloseAsync();
    }

    public async Task Cancel()
    {
        _tcs.SetResult(null);
        await CloseAsync();
    }
}

// ── Caller ────────────────────────────────────────────────────────────
var filterVm = NavigationService.GetViewModel<FilterViewModel>();
var criteria = await NavigationService
    .ShowViewModelForResultAsync<FilterViewModel, FilterCriteria?>(filterVm);

if (criteria != null)
    ApplyFilter(criteria);
```

**Rules for all modal dialogs:**
- Always resolve `_tcs` before calling `CloseAsync()` — never leave it hanging.
- Do **not** use `BackCommand` or `NavigateBackAsync` inside modal VMs; close via `CloseAsync()`.
- The caller's `await` unblocks as soon as `GetResultAsync()` completes.

### 7c — Sub-navigation from a modal VM

`ShowViewModelForResultAsync` does **not** inject `NavigationService` into the target VM. If a modal VM needs to show its own sub-dialogs (e.g. an info popup triggered from within the modal), the parent must call `SetNavigationService` before showing the modal:

```csharp
// Parent VM (has NavigationService from navigation framework)
var modalVm = new MyModalViewModel(data, service);
modalVm.SetNavigationService(NavigationService);    // required for sub-navigation
await NavigationService.ShowViewModelForResultAsync<MyModalViewModel, ResultType>(modalVm);
```

> ⚠️ **Missing `SetNavigationService`** → the modal VM's `NavigationService` property will throw `ArgumentNullException` on first access.

---

## §8 — Action Dialogs (Built-in)

For simple user choices that don't need a custom screen.

```csharp
var yes = new UiAction { Title = "Delete" };
var no  = new UiAction { Title = "Cancel" };

var chosen = await NavigationService.AskForActionAsync(
    "Delete item?",
    "This cannot be undone.",
    yes, no);

if (chosen == yes)
    await DeleteAsync();
```

`UiAction` also supports `Command` / `CommandParameter` for button-specific logic.

---

## §9 — Lifecycle Patterns

### Reactive subscriptions

```csharp
private IDisposable? _sub;

public override void AttachHandlers()
{
    base.AttachHandlers();
    _sub = _service.Updates
        .ObserveOn(_dispatcher.Scheduler)
        .Subscribe(OnUpdate);
}

public override void DetachHandlers()
{
    _sub?.Dispose();
    base.DetachHandlers();
}
```

### Child ViewModels (composed inline, no navigation)

```csharp
public class ParentViewModel : BaseViewModel
{
    public MapConfigViewModel MapConfig { get; }

    public ParentViewModel(IMapService mapService)
    {
        MapConfig = new MapConfigViewModel(mapService);
    }
}
```

### IDisposable

Implement when the VM owns resources that outlive visual-tree detach (and follow the
analyzer gate's disposal rules in `src/`):

```csharp
public class MyViewModel : BaseViewModel, IDisposable
{
    public void Dispose()
    {
        _subscription?.Dispose();
        GC.SuppressFinalize(this);
    }
}
```

---

## §10 — Checklist for New Screens

When adding a screen, do **all** of these steps:

- [ ] Create `XyzViewModel : BaseViewModel` in `src/Vovachka.Presentation/` with a platform-neutral namespace
- [ ] Register `services.AddTransient<XyzViewModel>()` in the host composition root's DI setup
- [ ] Create/bind the Gum screen or component in `Vovachka.UI` (no game rules, no direct engine mutation)
- [ ] For the optional Avalonia host, create `XyzView : BaseView<XyzViewModel>` in the Avalonia project
- [ ] Register the view/VM pair in `RegisterViews` for the host's navigation implementation
- [ ] Navigate using `GetNewViewModel<XyzViewModel>()` (not `new XyzViewModel(...)`)
- [ ] Put startup logic in `AttachHandlers`, not the constructor
- [ ] Clean up subscriptions/resources in `DetachHandlers`
- [ ] Use `AsyncCommand` for any async `ICommand`
- [ ] Add deterministic unit tests in `tests/Vovachka.Presentation.Tests` (see `generate-unit-tests`)

---

## §11 — Anti-Patterns to Avoid

| ❌ Don't | ✅ Do instead |
|---|---|
| Reference Avalonia/Gum/MonoGame packages from `Vovachka.Presentation` | Keep Presentation on `Sanet.MVVM.Core` only |
| Add game rules or direct engine mutation in `Vovachka.UI` | Expose actions as view model commands/properties |
| Put business logic or VM/subscription logic in hosts | Keep hosts to composition roots and platform adapters |
| `new MyViewModel(...)` directly for navigated screens | `NavigationService.GetNewViewModel<MyViewModel>()` |
| Start async work in constructor | Use `AttachHandlers` |
| Subscribe in constructor | Subscribe in `AttachHandlers`, unsubscribe in `DetachHandlers` |
| Forget to register view/VM pair | Always add to `RegisterViews` |
| Use `NavigateToViewModelAsync` for modal/popup dialogs | Use `ShowViewModelForResultAsync` |
| Resolve `NavigationService` in constructor | Access it lazily via the `NavigationService` property |
| Use `NavigationService` in a modal VM without calling `SetNavigationService` first | Parent calls `modalVm.SetNavigationService(NavigationService)` before `ShowViewModelForResultAsync` |

---

## §12 — External Navigation

`IExternalNavigationService` (from `Sanet.MVVM.Core.Services`) opens URLs and emails in the user's default browser or mail client. Platform-specific implementations are provided by `Sanet.MVVM.ExternalNavigation.*` packages, which belong in platform heads, not in `Vovachka.Presentation`.

### DI Registration

Register one platform-specific implementation per head project (see §2):

```csharp
// Desktop (Program.cs or DesktopServices.cs)
services.AddDesktopExternalNavigation();

// Android
services.AddAndroidExternalNavigation();

// iOS
services.AddIosExternalNavigation();

// Browser (WASM)
services.AddBrowserExternalNavigation();
```

### Usage in a ViewModel

Inject `IExternalNavigationService` via constructor and wrap calls in `AsyncCommand`:

```csharp
using System.Windows.Input;
using AsyncAwaitBestPractices.MVVM;
using Sanet.MVVM.Core.Services;
using Sanet.MVVM.Core.ViewModels;

namespace Sanet.Vovachka.Presentation.ViewModels;

public class AboutViewModel : BaseViewModel
{
    public AboutViewModel(IExternalNavigationService externalNavigationService)
    {
        OpenGitHubCommand = new AsyncCommand(
            () => externalNavigationService.OpenUrlAsync("https://github.com/example"));
        OpenContactCommand = new AsyncCommand(
            () => externalNavigationService.OpenEmailAsync("user@example.com", "Subject"));
    }

    public ICommand OpenGitHubCommand { get; }
    public ICommand OpenContactCommand { get; }
}
```

**Available methods:**

| Method | Purpose |
|---|---|
| `OpenUrlAsync(string url)` | Opens the URL in the default browser or external app |
| `OpenEmailAsync(string emailAddress, string subject)` | Opens the mail client with pre-filled recipient and subject |

**Rules:**
- Both methods are fire-and-forget (return `Task.CompletedTask` on most platforms, `await` on iOS).
- Exceptions are caught internally — never re-thrown. Log if needed.
- Always wrap in `AsyncCommand` (or similar) when binding to UI commands.
- The service is a singleton — safe to inject and hold in any ViewModel.

### Testing

Mock `IExternalNavigationService` with NSubstitute in `tests/Vovachka.Presentation.Tests`,
following the project-wide conventions in `tests/AGENTS.md`:

```csharp
using Sanet.MVVM.Core.Services;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests.ViewModels;

public class AboutViewModelTests
{
    private readonly AboutViewModel _sut;
    private readonly IExternalNavigationService _navService =
        Substitute.For<IExternalNavigationService>();

    public AboutViewModelTests()
    {
        _sut = new AboutViewModel(_navService);
    }

    [Fact]
    public async Task OpenGitHubCommand_WhenExecuted_OpensRepositoryUrl()
    {
        // Arrange

        // Act
        _sut.OpenGitHubCommand.Execute(null);

        // Assert
        await _navService.Received(1).OpenUrlAsync("https://github.com/example");
    }
}
```

Follow `tests/AGENTS.md`: use xUnit.net v3, Shouldly assertions, and NSubstitute test doubles.
The `Xunit`, `NSubstitute`, and `Shouldly` global usings already come from
`tests/Directory.Build.props`; do not repeat them in test files.
