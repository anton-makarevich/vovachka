using System.Windows.Input;
using Sanet.Quest.Core;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

/// <summary>UI-safe string and coordinate command facade over <see cref="SceneViewModel"/>.</summary>
public sealed class SceneUiCommands
{
    private readonly SceneViewModel _scene;

    /// <summary>Creates UI-safe commands that forward to the supplied scene view model.</summary>
    public SceneUiCommands(SceneViewModel scene)
    {
        ArgumentNullException.ThrowIfNull(scene);
        _scene = scene;
        ClickSceneCoordinateCommand = new RelayCommand<SceneCoordinate>(
            coordinate => _scene.ClickScenePoint(new ScenePoint(coordinate.X, coordinate.Y)),
            coordinate => _scene.ClickScenePointCommand.CanExecute(new ScenePoint(coordinate.X, coordinate.Y)));
        ClickHotspotByIdCommand = new RelayCommand<string>(
            ClickHotspotById,
            CanClickHotspotById);
        WalkToCoordinateCommand = new RelayCommand<SceneCoordinate>(
            coordinate => _scene.WalkTo(new ScenePoint(coordinate.X, coordinate.Y)),
            coordinate => _scene.WalkToCommand.CanExecute(new ScenePoint(coordinate.X, coordinate.Y)));
    }

    /// <summary>Command that hit-tests and interacts at a scene-space coordinate.</summary>
    public ICommand ClickSceneCoordinateCommand { get; }

    /// <summary>Command that interacts with a hotspot identifier string.</summary>
    public ICommand ClickHotspotByIdCommand { get; }

    /// <summary>Command that walks the hero to a scene-space coordinate.</summary>
    public ICommand WalkToCoordinateCommand { get; }

    private void ClickHotspotById(string id)
    {
        if (!string.IsNullOrWhiteSpace(id))
        {
            _scene.ClickHotspot(new HotspotId(id));
        }
    }

    private bool CanClickHotspotById(string id) =>
        !string.IsNullOrWhiteSpace(id) &&
        _scene.ClickHotspotCommand.CanExecute(new HotspotId(id));
}
