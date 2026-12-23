---
name: sanet-mvvm
description: "Use this skill whenever working in Vovachka on Sanet.MVVM code: creating or editing view models, commands, presentation state, navigation, modal/action dialogs, DI registration, or lifecycle handling (AttachHandlers / DetachHandlers). Triggers include touching src/Vovachka.Presentation, wiring view models into a MonoGame/Gum or Avalonia host, binding Gum UI to view models, passing data between screens, composing child view models, managing reactive subscriptions, or opening URLs/emails through IExternalNavigationService. Consult this skill even for seemingly small ViewModel or command changes — the framework and Vovachka's layer boundaries have specific patterns that must be followed."
metadata:
  author: Anton Makarevich
  version: "1.3"
  framework: Sanet.MVVM
  platform: Vovachka (Gum/MonoGame primary, Avalonia optional)
---
# Sanet.MVVM – Agent Reference

Lightweight MVVM framework used by Vovachka's platform-neutral presentation layer. The
framework's packages include:

`Sanet.MVVM.Core` · `Sanet.MVVM.Views.Gum` · `Sanet.MVVM.Navigation.Gum` ·
`Sanet.MVVM.Navigation.Avalonia` · `Sanet.MVVM.Views.Avalonia` · `Sanet.MVVM.DI.Avalonia` ·
`Sanet.MVVM.ExternalNavigation.Desktop` · `Sanet.MVVM.ExternalNavigation.Android` ·
`Sanet.MVVM.ExternalNavigation.iOS` · `Sanet.MVVM.ExternalNavigation.Browser`

## Vovachka constraints (read first)

- `Vovachka.Presentation` references **only `Sanet.MVVM.Core`** (currently 1.8.0) and must
  stay platform-neutral. Do not add Avalonia, Gum, or MonoGame packages there, including any
  non-core `Sanet.MVVM` package (`Sanet.MVVM.Views.Gum`, `Sanet.MVVM.Navigation.Gum`,
  `Sanet.MVVM.Navigation.Avalonia`, `Sanet.MVVM.Views.Avalonia`, `Sanet.MVVM.DI.Avalonia`,
  `Sanet.MVVM.ExternalNavigation.*`).
- `Vovachka.UI` (Gum) references `FlatRedBall.GumCommon` (2026.12.2.1) and
  `Sanet.MVVM.Views.Gum` (1.8.12210, pulling `Sanet.MVVM.Core` 1.8.0 transitively). It holds
  layout and bindings only: Gum screens derive from `BaseView<TViewModel>` and use explicit
  `IGumViewLifecycle` attach/detach. It must not contain game rules, mutate engine state
  directly, or reference `Sanet.MVVM.Navigation.Gum` or renderer packages.
- ViewModels, commands, and UI state live in `src/Vovachka.Presentation/` under the
  `Sanet.Vovachka.Presentation` namespace. Follow `AGENTS.md`: one public type per file
  named after the type, file-scoped namespaces, nullable reference types enabled, inject
  collaborators, avoid work in constructors, and keep public contracts documented with XML
  documentation. Screen navigation lives in presentation via `INavigationService`.
- Shared renderers (`src/Vovachka.Monogame/Vovachka.Monogame`, and the optional
  `src/Vovachka.Avalonia/Vovachka.Avalonia`) are composition roots and platform adapters only.
  A Gum renderer implements `IGumNavigationHost` (owning the root container, current screen,
  modal overlay + dimmed hit-test-blocking backdrop, and game-loop marshalling), then
  constructs `GumNavigationService(serviceProvider, gumHost)` from
  `Sanet.MVVM.Navigation.Gum` (1.8.12210). Platform heads stay thin. Shared
  `Vovachka.<Renderer>` projects are not unit-tested.
- `Sanet.Quest` must not know about MVVM. `Vovachka.Game` must not reference UI, Gum,
  MonoGame, or Avalonia. Dependencies point inward only:
  `Hosts -> UI -> Presentation -> Game -> Engine`.
- The MonoGame/Gum host is primary; the Avalonia host is optional and secondary. Only the
  Avalonia projects may use Avalonia-specific Sanet.MVVM packages. Gum navigation is provided
  by the renderer-neutral `Sanet.MVVM.Navigation.Gum` package; do not add an ad-hoc
  `INavigationService` implementation or new framework code for Gum screens.
- Before adding view models, Gum views, or navigation, consult the Sanet.MVVM source and docs
  in the sibling checkout `../Sanet.Mvvm` when it is present (upstream:
  https://github.com/anton-makarevich/Sanet.MVVM) and the installed package READMEs
  (`Sanet.MVVM.Core`, `Sanet.MVVM.Views.Gum`, `Sanet.MVVM.Navigation.Gum`).
- Test presentation logic in `tests/Vovachka.Presentation.Tests` and UI binding/lifecycle
  behavior in `tests/Vovachka.UI.Tests` with xUnit.net v3 + Shouldly + NSubstitute (see
  `tests/AGENTS.md` and the `generate-unit-tests` skill). Do not test framework or
  third-party behaviour.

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
  services, implement `IGumNavigationHost` in the renderer/host, and construct
  `GumNavigationService(serviceProvider, gumHost)` from `Sanet.MVVM.Navigation.Gum`. Register
  each view/view-model pair and navigate to the initial `MainMenuViewModel` (`MainMenuScreen`).
  Keep Gum/MonoGame types out of Presentation. `Sanet.MVVM.Navigation.Gum` ships the Gum
  navigation implementation; only the host adapter is custom.
- **Avalonia host (optional, when adopted):** the shared `Vovachka.Avalonia` project may use
  the Avalonia integration packages. Keep this code in the Avalonia renderer/head projects.
  Mirror MakaMek's setup: build the provider in `App.axaml.cs`, construct the navigation
  service from `ApplicationLifetime`, register views, then install the initial view as
  `MainWindow.Content` (or the single-view `ContentControl.Content`) before any navigation.

```csharp
// Shared MonoGame/Gum renderer — composition root (initialize Gum/renderer first)
var services = new ServiceCollection();
services.RegisterAppServices();          // domain services: singleton
services.RegisterViewModels();           // view models: transient
var serviceProvider = services.BuildServiceProvider();

// Implement IGumNavigationHost in the renderer/host:
//   CurrentScreen (shows/replaces the current screen in the root container),
//   ShowOverlay (content + dimmed hit-test-blocking backdrop), RemoveOverlay,
//   and InvokeAsync (marshal to the Gum/game-loop thread).
var gumHost = new MyGumNavigationHost(gumRoot);
var navigation = new GumNavigationService(serviceProvider, gumHost);

navigation.RegisterViews(typeof(MainMenuScreen), typeof(MainMenuViewModel));
navigation.RegisterViews(typeof(GameScreen), typeof(GameViewModel)); // each VM type once

await navigation.NavigateToViewModelAsync<MainMenuViewModel>();
// Alternatively a host may already show and attach an initial IGumViewLifecycle screen
// before handing it to navigation; see §6.
```

```csharp
// Optional Avalonia desktop head — Program.cs
AppBuilder.Configure<App>()
    .UsePlatformDetect()
    .UseDependencyInjection(services =>
    {
        services.RegisterAppServices();
        services.RegisterViewModels();
    })
    .StartWithClassicDesktopLifetime(args);

// Shared Avalonia renderer — App.axaml.cs, OnFrameworkInitializationCompleted
if (Resources[AppBuilderExtensions.ServiceCollectionResourceKey]
        is not IServiceCollection services)
    throw new InvalidOperationException("Services are not initialized");

var sp = services.BuildServiceProvider();

switch (ApplicationLifetime)
{
    case IClassicDesktopStyleApplicationLifetime desktop:
        var desktopNavigation = new NavigationService(desktop, sp);
        RegisterViews(desktopNavigation);                 // see §5

        var mainVm = desktopNavigation.GetViewModel<MainViewModel>()
            ?? throw new InvalidOperationException("MainViewModel is not registered");
        var mainView = new MainView { ViewModel = mainVm };

        // NavigationService reads MainWindow.Content as the current view and ignores
        // navigation while it is null — install the initial view before navigating.
        desktop.MainWindow = new MainWindow { Content = mainView };
        break;

    case ISingleViewApplicationLifetime singleView:
        var wrapper = new ContentControl();
        var singleViewNavigation = new SingleViewNavigationService(singleView, wrapper, sp);
        RegisterViews(singleViewNavigation);

        var singleViewVm = singleViewNavigation.GetViewModel<MainViewModel>()
            ?? throw new InvalidOperationException("MainViewModel is not registered");
        wrapper.Content = new MainView { ViewModel = singleViewVm };
        break;
}

base.OnFrameworkInitializationCompleted();
```

> On Android, `IActivityApplicationLifetime` derives from `ISingleViewApplicationLifetime`;
> also set `activityLifetime.MainViewFactory = () => wrapper` (see MakaMek's `App.axaml.cs`).
>
> `IGumNavigationHost` expectations: `CurrentScreen`, `ShowOverlay`, and `RemoveOverlay` are
> called only from the Gum/game-loop thread inside `InvokeAsync`; `ShowOverlay` adds content
> above the screen with a dimmed hit-test-blocking backdrop and rolls back on failure;
> `RemoveOverlay` removes both content and backdrop; never assume `SynchronizationContext`
> is set. See `Sanet.MVVM.Navigation.Gum`'s README for a minimal adapter.

---

## §2 — Dependency Injection

**Rules:**
- `INavigationService` → **created by the host/composition root**, not resolved from DI:
  - Gum/MonoGame: construct `new GumNavigationService(serviceProvider, gumHost)` after
    building the provider and implementing `IGumNavigationHost` in the renderer/host.
  - Avalonia (optional): construct `new NavigationService(desktopLifetime, sp)` or
    `new SingleViewNavigationService(singleViewLifetime, contentControl, sp)` in `App` after
    building the service provider. Avalonia's `ApplicationLifetime` is not registered in the
    DI container, so a factory calling `sp.GetRequiredService<IClassicDesktopStyleApplicationLifetime>()`
    will throw. If you register the navigation service in DI, register the lifetime instance
    too or pass the lifetime directly.
- ViewModels → **transient** (fresh state on every `GetNewViewModel<T>()` /
  `GetNewViewModelAsync<T>()` call).
- Shared services (repositories, settings, etc.) → **singleton**.
- `IExternalNavigationService` → **singleton**, registered in a platform head with the
  matching platform-specific extension method when that package is referenced.

```csharp
// Gum/MonoGame renderer composition root (see §1)
var navigation = new GumNavigationService(serviceProvider, gumHost);

// Optional Avalonia App.axaml.cs — construct navigation from the lifetime (see §1)
// var navigationService = new NavigationService(desktopLifetime, serviceProvider);
// Single-view heads:
// var navigationService = new SingleViewNavigationService(singleViewLifetime, contentControl, serviceProvider);

// Service registrations
services.AddTransient<MainMenuViewModel>();
services.AddTransient<GameViewModel>();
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
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        LoadDataAsync(_cts.Token).SafeFireAndForget(OnLoadFailed);
        _gameService.SomethingChanged += OnSomethingChanged;
    }

    public override void DetachHandlers()   // view detached
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
        _gameService.SomethingChanged -= OnSomethingChanged;
        base.DetachHandlers();
    }

    private async Task LoadDataAsync(CancellationToken cancellationToken)
    {
        try
        {
            // await work passing cancellationToken ...
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Expected when the view detaches.
        }
    }

    private static void OnLoadFailed(Exception exception)
    {
        // Log/report unexpected failures; cancellation is handled by LoadDataAsync.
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
| `CloseAsync(result)` | Protected; calls `NavigationService.CloseAsync()`, then raises `OnResult` when `ExpectsResult` is set. On Gum, `CloseAsync()` clears the current screen (not a back-stack pop); on Avalonia it throws `NotImplementedException`. Complete modal results through `IResultProvider<TResult>` instead (see §7). |
| `SetProperty(ref field, value)` | Property + change notification |
| `NotifyPropertyChanged(nameof(X))` | Manual single-prop notification |
| `NotifyAllPropertiesChanged()` | Refresh all bindings |

---

## §4 — UI binding

### Gum UI (primary)

`Vovachka.UI` references `FlatRedBall.GumCommon` and `Sanet.MVVM.Views.Gum` and contains
layout and bindings only. Screen classes derive from `BaseView<TViewModel>` (a Gum Forms
`Panel`) and must have a public parameterless constructor so navigation can create them with
`Activator.CreateInstance`. `BaseView<TViewModel>` assigns `ViewModel` to Gum's
`BindingContext` and then calls `OnViewModelSet()`; bind child Gum controls via
`SetBinding`/`BindingContext` or through testable binder classes over visual interfaces.

**Lifecycle is explicit for Gum.** Gum Forms has no reliable visual-tree attached/detached
events, so `BaseView<TViewModel>` implements `IGumViewLifecycle`:

- `Attach()` calls the current view model's `AttachHandlers()` at most once; `Detach()` calls
  `DetachHandlers()` at most once. Both are idempotent, and handlers are never called from the
  constructor.
- The navigation service/host is responsible for calling `Attach()` when a view is shown and
  `Detach()` when it is hidden. Navigation owns switching screens and lifecycle; UI screens
  and binders must not attach/detach view-model handlers themselves.
- If a screen coordinates extra binder subscriptions (like Vovachka's `MainMenuScreen` and
  `GameScreen`), it implements/forwards `IGumViewLifecycle.Attach`/`Detach`, attaches only its
  own binders there, and calls `base.Attach()`/`base.Detach()` so `BaseView` remains the sole
  caller of the view model's `AttachHandlers()`/`DetachHandlers()`.
- Bind each binder's own subscriptions in its `Attach()` and clean them in `Detach()`; do not
  duplicate view-model subscription or invoke `AttachHandlers()`/`DetachHandlers()` from a
  binder, `OnViewModelSet()`, or a UI component constructor.
- Gum/MonoGame types and APIs stay out of `Vovachka.Presentation`; consume view models through
  their platform-neutral properties and `ICommand`s. Gum UI must never bypass view models to
  change engine state.
- Game overlays (inventory, message log, dialogue, save/load, pause menu) are state-bound
  components of `GameScreen`, not navigation entries; navigate only between screens such as
  `MainMenuScreen` and `GameScreen`.

```csharp
// MainMenuScreen.cs — Gum view with explicit lifecycle coordination
public sealed class MainMenuScreen : BaseView<MainMenuViewModel>, IGumViewLifecycle, IDisposable
{
    public MainMenuScreen() { /* build/add Gum child controls */ }

    public new void Attach()
    {
        // Detach/attach only this screen's binder subscriptions; call base.Attach() once.
    }

    protected override void OnViewModelSet()
    {
        // Rebind the newly assigned ViewModel; BaseView owns BindingContext and VM lifecycle.
    }

    void IGumViewLifecycle.Attach() => Attach();
    void IGumViewLifecycle.Detach() => Detach();
}
```

### Avalonia views (optional host)

The `BaseView<TViewModel>` integration lives in `Sanet.MVVM.Views.Avalonia`, which belongs in
the Avalonia projects only — never in `Vovachka.Presentation` or `Vovachka.UI`.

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
root.

```csharp
void RegisterViews(INavigationService nav)
{
    // Gum host (GumNavigationService): Gum Forms BaseView<TViewModel> views with a public
    // parameterless constructor, and view models resolvable from the service provider.
    nav.RegisterViews(typeof(MainMenuScreen), typeof(MainMenuViewModel));
    nav.RegisterViews(typeof(GameScreen), typeof(GameViewModel));

    // Optional Avalonia host:
    // nav.RegisterViews(typeof(MainView),     typeof(MainViewModel));
    // nav.RegisterViews(typeof(FilterView),   typeof(FilterViewModel));

    // Responsive / platform variants — register each VM type exactly once
    if (IsMobile())
        nav.RegisterViews(typeof(DetailViewNarrow), typeof(DetailViewModel));
    else
        nav.RegisterViews(typeof(DetailViewWide),   typeof(DetailViewModel));
}
```

> ⚠️ Missing registration → runtime exception on first navigation to that VM.
> Registering the same ViewModel type twice → `ArgumentException` because navigation
> implementations store mappings with `Dictionary.Add`. Register `MainMenuViewModel` and
> `GameViewModel` once each in the Gum renderer composition root.
>
> Views must implement `IBaseView` and, for Gum, derive from Gum's `FrameworkElement` (for
> example `BaseView<TViewModel>` from `Sanet.MVVM.Views.Gum`) with a public parameterless
> constructor. View models must be resolvable from the supplied `IServiceProvider` for the
> parameterless navigation overloads.

---

## §6 — Navigation

```csharp
// ── Forward (fresh state) ──────────────────────────────────────────────
var vm = await NavigationService.GetNewViewModelAsync<GameViewModel>()
    ?? throw new InvalidOperationException("GameViewModel not registered");
vm.ItemId = selectedId;          // pass data via properties before navigating
await NavigationService.NavigateToViewModelAsync(vm);

// Or the synchronous overload when waiting for async teardown is unnecessary:
// var vm = NavigationService.GetNewViewModel<GameViewModel>()
//     ?? throw new InvalidOperationException("GameViewModel not registered");

// ── Forward (reuse existing state) ────────────────────────────────────
var vm = NavigationService.GetViewModel<SharedViewModel>();
await NavigationService.NavigateToViewModelAsync(vm);

// ── Back ───────────────────────────────────────────────────────────────
await NavigationService.NavigateBackAsync();

// ── Root ───────────────────────────────────────────────────────────────
await NavigationService.NavigateToRootAsync();

// ── Close the current Gum screen ───────────────────────────────────────
await NavigationService.CloseAsync();   // clears current screen; does not pop/restore

// ── Check registration ─────────────────────────────────────────────────
bool ok = NavigationService.HasViewModel<SomeViewModel>();
```

**Gum host behavior:**
- `NavigateToViewModelAsync` / `ShowViewModelAsync` push the current screen onto the back
  stack and replace the host's current screen; `NavigateBackAsync` detaches the current view,
  pops/restores the previous view, and attaches it (no-op when the back stack is empty).
  `NavigateToRootAsync` restores the bottom back-stack view and clears the stack (no-op when
  empty).
- If the host starts with an initial screen already shown, the host owns attaching that
  initial `IGumViewLifecycle` view (or calling `AttachHandlers()` for a plain `IBaseView`)
  before handing it to `GumNavigationService`; the navigation service then pushes it onto the
  back stack on the first forward navigation and owns detaching/re-attaching it afterward.
- `CloseAsync()` clears the current screen (detaches it and sets
  `IGumNavigationHost.CurrentScreen` to `null`). It does **not** pop or restore views from the
  back stack — use `NavigateBackAsync()` for that. With no current screen it is a no-op, and
  the back stack is left untouched.
- All screen/overlay UI work is marshalled through `IGumNavigationHost.InvokeAsync` to the
  Gum/game-loop thread. Do not assume a `SynchronizationContext` is set.
- Navigation service is injected lazily: access the inherited `NavigationService` property
  inside view-model methods, not constructors (the navigation service calls
  `SetNavigationService` when creating/navigating a view model).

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
dialog returns a value. On Gum, the registered view is shown through
`IGumNavigationHost.ShowOverlay` above the current screen with a dimmed, hit-test-blocking
backdrop; it is **not** pushed onto the back stack. The navigation service detaches and
removes the overlay in a `finally` block when the result task completes, faults, or is
cancelled, and marshals all overlay work through `IGumNavigationHost.InvokeAsync`.

### 7a — Modal without a return value

When you just need to show a popup and don't need data back, implement `IResultProvider<bool>` (or any throwaway type) and complete it when the user closes the dialog:

```csharp
public class InfoDialogViewModel : BaseViewModel, IResultProvider<bool>
{
    private readonly TaskCompletionSource<bool> _tcs = new();

    public Task<bool> GetResultAsync() => _tcs.Task;

    public Task Close()
    {
        _tcs.TrySetResult(true);   // value is ignored by caller
        return Task.CompletedTask;
    }
}

// ── Caller — create a fresh VM for each opening ───────────────────────
var dialogVm = new InfoDialogViewModel();
await NavigationService.ShowViewModelForResultAsync<InfoDialogViewModel, bool>(dialogVm);
// execution continues here after the user completes the result task
```

### 7b — Modal with a typed return value

When the dialog must hand data back to the caller, use a meaningful result type:

```csharp
public class FilterViewModel : BaseViewModel, IResultProvider<FilterCriteria?>
{
    private readonly TaskCompletionSource<FilterCriteria?> _tcs = new();

    public Task<FilterCriteria?> GetResultAsync() => _tcs.Task;

    public Task Apply()
    {
        _tcs.TrySetResult(BuildCriteria());
        return Task.CompletedTask;
    }

    public Task Cancel()
    {
        _tcs.TrySetResult(null);
        return Task.CompletedTask;
    }
}

// ── Caller — create a fresh VM for each opening ───────────────────────
var filterVm = new FilterViewModel(...);
var criteria = await NavigationService
    .ShowViewModelForResultAsync<FilterViewModel, FilterCriteria?>(filterVm);

if (criteria != null)
    ApplyFilter(criteria);
```

**Rules for all modal dialogs:**
- Always complete `_tcs` with `TrySetResult(...)` when the user confirms or cancels — never leave it hanging.
- Result view models **complete their own `IResultProvider<TResult>` task directly**. Do **not**
  call the inherited `BaseViewModel.CloseAsync(result)` (or `NavigationService.CloseAsync()`)
  from a result overlay:
  - Gum's `CloseAsync()` clears the underlying current screen rather than dismissing the
    overlay, so it can close the wrong screen.
  - Avalonia's `CloseAsync()` is not implemented and throws `NotImplementedException`.
  Completing the result task is what removes the Gum overlay (detach + `RemoveOverlay` in the
  service's `finally`).
- Do **not** use `BackCommand` or `NavigateBackAsync` inside modal VMs; complete the result instead.
- Create a **fresh ViewModel instance for every opening**. `GetViewModel<T>()` returns the cached
  instance, so reusing it reuses an already-completed `_tcs` (and `SetResult` would throw). Use
  `new`/a factory, or `GetNewViewModel<T>()` when the VM is parameterless and DI-registered.
- Register the overlay's view/view-model pair with the navigation service like any screen; the
  view must be a Gum `FrameworkElement` (`BaseView<TViewModel>`) with a public parameterless
  constructor.
- The caller's `await` unblocks as soon as `GetResultAsync()` completes, after cleanup runs.

### 7c — Sub-navigation from a modal VM

Gum's `ShowViewModelForResultAsync` assigns the navigation service to the overlay view model
via `SetNavigationService`, so a Gum modal can use the inherited `NavigationService` for
sub-dialogs (for example an info popup triggered from within the modal). Avalonia's
implementation does not inject the navigation service; if the modal VM must navigate on
both hosts, call `SetNavigationService` explicitly in the parent before showing it:

```csharp
// Parent VM (has NavigationService from navigation framework)
var modalVm = new MyModalViewModel(data, service);
modalVm.SetNavigationService(NavigationService);    // portable for Avalonia; Gum also sets it
await NavigationService.ShowViewModelForResultAsync<MyModalViewModel, ResultType>(modalVm);
```

> ⚠️ On Avalonia, missing `SetNavigationService` → the modal VM's `NavigationService`
> property throws `ArgumentNullException` on first access.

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

On Gum, `AskForActionAsync` creates a Gum Forms modal dialog overlay (marshalled through
`IGumNavigationHost.InvokeAsync` and shown via `ShowOverlay` with a dimmed hit-test-blocking
backdrop). It returns the selected `UiAction`, or `null` when the dialog is canceled (for
example with Escape) or closed. **It does not execute `UiAction.Command`** — the caller decides
what to do with the returned action. It requires no view registration, and Gum must already be
initialized so the dialog's Forms controls can create their visuals. `UiAction` also carries
optional `Command`/`CommandParameter` data; inspect or execute them in the caller if needed.

---

## §9 — Lifecycle Patterns

### Lifecycle ownership (Gum)

- `BaseViewModel.AttachHandlers()` subscribes and `DetachHandlers()` unsubscribes. Gum has no
  reliable visual-tree events, so `BaseView<TViewModel>` implements `IGumViewLifecycle`:
  the navigation service/host calls `Attach()` when the screen is shown and `Detach()` when it
  is hidden; those calls invoke the view model's handlers at most once per attach/detach.
- Do not call `AttachHandlers()`/`DetachHandlers()` from a screen constructor, binder,
  `OnViewModelSet`, or in addition to `BaseView` — duplicate calls double-subscribe or
  unsubscribe. A screen that owns binder subscriptions coordinates them in its own
  `IGumViewLifecycle` `Attach`/`Detach` and calls `base.Attach()`/`base.Detach()` once.
- If a host starts with an initial screen already shown, the host attaches that initial
  `IGumViewLifecycle` view (or calls `AttachHandlers()` for a plain `IBaseView`) before handing
  it to the navigation service; after that the navigation service owns attach/detach.
- `Vovachka.Presentation` view models keep async work cancellable and idempotent across
  Attach/Detach cycles (see `MainMenuViewModel` and `GameViewModel` in the repo).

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
- [ ] Create the Gum screen in `Vovachka.UI` deriving from `Sanet.MVVM.Views.Gum` `BaseView<XyzViewModel>` with a public parameterless constructor and `OnViewModelSet` bindings (no game rules, no direct engine mutation, no navigation)
- [ ] Coordinate only screen-owned binder subscriptions in `IGumViewLifecycle.Attach`/`Detach` and call `base.Attach()`/`base.Detach()`; never call the VM's `AttachHandlers`/`DetachHandlers` from binders or constructors
- [ ] Register the Gum view/VM pair once in the renderer composition root (`RegisterViews(typeof(XyzScreen), typeof(XyzViewModel))` with `GumNavigationService`)
- [ ] For the optional Avalonia host, create `XyzView : BaseView<XyzViewModel>` in the Avalonia project
- [ ] Navigate using `GetNewViewModel<XyzViewModel>()` / `GetNewViewModelAsync<XyzViewModel>()` (not `new XyzViewModel(...)`)
- [ ] Put startup logic in `AttachHandlers`, not the constructor
- [ ] Clean up subscriptions/resources in `DetachHandlers`
- [ ] Keep HUD/game overlays as state-bound components of the game screen, not navigation entries
- [ ] Use `AsyncCommand` for any async `ICommand`
- [ ] Create modal dialog VMs fresh per opening and complete results via `IResultProvider<TResult>` directly (do not call `CloseAsync` on result overlays)
- [ ] Implement `IGumNavigationHost` only in the renderer/host and construct `GumNavigationService(serviceProvider, host)` there
- [ ] Add deterministic unit tests in `tests/Vovachka.Presentation.Tests` / `tests/Vovachka.UI.Tests` (see `generate-unit-tests`)

---

## §11 — Anti-Patterns to Avoid

| ❌ Don't | ✅ Do instead |
|---|---|
| Reference Avalonia/Gum/MonoGame/non-core `Sanet.MVVM` packages from `Vovachka.Presentation` | Keep Presentation on `Sanet.MVVM.Core` only |
| Add game rules or direct engine mutation in `Vovachka.UI` | Expose actions as view model commands/properties |
| Reference `Sanet.MVVM.Navigation.Gum` or renderer packages from `Vovachka.UI` | Keep Gum navigation and `IGumNavigationHost` in the renderer/host; UI uses `Sanet.MVVM.Views.Gum` only |
| Put business logic or VM/subscription logic in hosts | Keep hosts to composition roots and platform adapters |
| Implement an ad-hoc Gum `INavigationService` or framework extension | Implement `IGumNavigationHost` in the renderer and use `GumNavigationService` from `Sanet.MVVM.Navigation.Gum` |
| `new MyViewModel(...)` directly for navigated screens | `NavigationService.GetNewViewModel<MyViewModel>()` / `GetNewViewModelAsync<MyViewModel>()` |
| Manually switch screens or put `UiShell` state switching in UI | Navigate through `INavigationService`; overlays are state-bound components |
| Start async work in constructor | Use `AttachHandlers` |
| Subscribe in constructor | Subscribe in `AttachHandlers`, unsubscribe in `DetachHandlers` |
| Call VM `AttachHandlers`/`DetachHandlers` from a binder, `OnViewModelSet`, or in addition to `BaseView` | Let `BaseView<TViewModel>`/`IGumViewLifecycle` own VM lifecycle; binders own only their own subscriptions |
| Create Gum controls before Gum/renderer initialization | Initialize Gum in the renderer/host first; construct screens only after that |
| Forget to register view/VM pair | Always add to `RegisterViews` (each VM type once) |
| Register the same VM type twice (including responsive variants) | Register each VM type exactly once |
| Use `NavigateToViewModelAsync` for modal/popup dialogs | Use `ShowViewModelForResultAsync` |
| Reuse a cached dialog VM via `GetViewModel<T>()` | Create a fresh VM per opening |
| Call `CloseAsync()` from a result overlay | Complete the overlay's own `IResultProvider<TResult>` task; on Gum `CloseAsync` clears the underlying current screen and on Avalonia it throws |
| Resolve `NavigationService` in constructor | Access it lazily via the `NavigationService` property |
| Use `NavigationService` in a modal VM without `SetNavigationService` on Avalonia (Gum sets it for result overlays) | Parent calls `modalVm.SetNavigationService(NavigationService)` before `ShowViewModelForResultAsync` when portability is needed |
| Assume `SynchronizationContext.Current` is set in a Gum host | Marshal UI work through `IGumNavigationHost.InvokeAsync` to the Gum/game-loop thread |
| Expect `AskForActionAsync` to execute `UiAction.Command` | Check the returned action and decide in the caller |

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
using AsyncAwaitBestPractices.MVVM;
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
        await ((IAsyncCommand)_sut.OpenGitHubCommand).ExecuteAsync();

        // Assert
        await _navService.Received(1).OpenUrlAsync("https://github.com/example");
    }
}
```

Await `IAsyncCommand.ExecuteAsync()` in tests instead of `ICommand.Execute(null)`, which is
fire-and-forget; otherwise assertions can race the command's asynchronous work.

Follow `tests/AGENTS.md`: use xUnit.net v3, Shouldly assertions, and NSubstitute test doubles.
The `Xunit`, `NSubstitute`, and `Shouldly` global usings already come from
`tests/Directory.Build.props`; do not repeat them in test files.
