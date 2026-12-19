using mgcore.Inspection;

namespace ChuzzleClone;

[DebugWindow("Scenes")]
public sealed class SceneDebugWindow : IDebugWindow
{
    public void Build(DebugWindowBuilder ui, DebugContext context)
    {
        var game = context.GetGame<Game1>();
        ui.Label("title", "Switch scenes", fontSize: 20, color: "#F4C95D");
        ui.Row("scenes", row =>
        {
            // One button per scene the manager found.
            foreach (var name in game.Scenes.SceneNames.Order(StringComparer.Ordinal))
                row.Button($"scene-{name}", name, () => game.Scenes.Switch(name));
        });
        ui.Label("state", "Each scene keeps its state while inactive.", fontSize: 12);
    }
}
