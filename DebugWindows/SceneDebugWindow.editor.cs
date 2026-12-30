using mgcore.Inspection;

namespace ChuzzleClone;

[DebugWindow("Scenes", Dynamic = true)]
public sealed class SceneDebugWindow : IDebugWindow
{
    private bool _subscribed;

    public void Build(DebugWindowBuilder ui, DebugContext context)
    {
        var game = context.GetGame<Game1>();
        if (!_subscribed)
        {
            _subscribed = true;
            game.Scenes.SceneNamesChanged += () => context.Refresh<SceneDebugWindow>();
        }
        ui.Label("title", "Switch scenes", fontSize: 20, color: "#F4C95D");
        ui.Row("scenes", row =>
        {
            // One button per scene class, plus scene files not compiled in yet.
            foreach (var name in game.Scenes.SceneNames.Order(StringComparer.Ordinal))
                row.Button($"scene-{name}", name, () => game.Scenes.Switch(name));
        });
        ui.Label("state", "Each scene keeps its state while inactive.", fontSize: 12);
    }
}
