using ChuzzleClone.GameScripts;
using Microsoft.Xna.Framework;
using mgcore.Inspection;
using mgcore.Rendering;

namespace ChuzzleClone;

/// <summary>Test for the shared selection: game code selects, and the window follows selections made in the sidebar.</summary>
[DebugWindow("Selection", Dynamic = true)]
public sealed class SelectionDebugWindow : IDebugWindow
{
    private readonly Random _random = new();
    private bool _subscribed;

    public void Build(DebugWindowBuilder ui, DebugContext context)
    {
        var game = context.GetGame<Game1>();
        if (!_subscribed)
        {
            _subscribed = true;
            // Fires for selections from the sidebar and from game code alike.
            EditorSelection.Changed += id =>
            {
                Console.WriteLine($"[Selection] Changed: {id?.ToString() ?? "none"}");
                context.Refresh<SelectionDebugWindow>();
            };
        }
        // Looked up again at each click: switching scenes does not rebuild this window.
        RenderScene? Render() => game.Scenes.Active?.Render;
        var render = Render();
        var selected = render is null ? null : EditorSelection.Find(render);

        ui.Label("title", "Selection", fontSize: 20, color: "#F4C95D");
        ui.Label("current", selected is not null
            ? $"Selected: {selected.DebugName ?? selected.Id.ToString()} at {selected.WorldPosition.X:0}, {selected.WorldPosition.Y:0}"
            : EditorSelection.SelectedId is { } id ? $"Selected {id}, which is not in the active scene" : "Nothing selected");
        ui.Label("help", "Select in the sidebar to update this line; the buttons select from game code.", fontSize: 12);
        ui.Space("gap", 8);
        ui.Row("select", row =>
        {
            row.Button("ball", "Select a random ball", () =>
            {
                var balls = Render() is { } scene ? All(scene).Where(e => e.Has<GridCell>()).ToArray() : [];
                if (balls.Length == 0) Console.WriteLine("[Selection] No balls in this scene.");
                else EditorSelection.Select(balls[_random.Next(balls.Length)]);
            });
            row.Button("root", "Select the scene root", () => EditorSelection.Select(Render()?.WorldRoots.FirstOrDefault()));
            row.Button("clear", "Clear", EditorSelection.Clear);
        });
        ui.Button("nudge", "Move the selected entity 20 px right", () =>
        {
            if (Render() is { } scene && EditorSelection.Find(scene) is { } entity)
                entity.Position += new Vector2(20, 0);
            else Console.WriteLine("[Selection] Nothing selected in this scene.");
        });
    }

    private static IEnumerable<RenderEntity> All(RenderScene render)
    {
        static IEnumerable<RenderEntity> Walk(RenderEntity entity) =>
            entity.Children.SelectMany(Walk).Prepend(entity);
        return render.WorldRoots.Concat(render.UIRoots).SelectMany(Walk);
    }
}
