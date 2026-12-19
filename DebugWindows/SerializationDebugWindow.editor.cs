using mgcore.Inspection;
using mgcore.Rendering;
using mgcore.Scenes;
using mgcore.Serialization;

namespace ChuzzleClone;

/// <summary>Round-trip test for mgcore serialization: save the active scene, then load it back as a static copy.</summary>
[DebugWindow("Serialization")]
public sealed class SerializationDebugWindow : IDebugWindow
{
    private static string FilePath => Path.Combine(AppContext.BaseDirectory, "serialization-test.scene.json");

    // The live roots set aside while a static copy is shown in their place.
    private (Scene Scene, RenderEntity[] World, RenderEntity[] UI)? _hidden;

    public void Build(DebugWindowBuilder ui, DebugContext context)
    {
        var game = context.GetGame<Game1>();
        var scenes = game.Scenes;
        Scene Active() => scenes.Active ?? throw new InvalidOperationException("No active scene yet.");

        ui.Label("title", "Serialization round trip", fontSize: 20, color: "#F4C95D");
        ui.Label("help", "Save writes the active scene's entities. Load replaces them with a static copy " +
            "read back from the file. The scene keeps running hidden until you show the live entities.", fontSize: 12);
        ui.Label("components", $"Registered components: {string.Join(", ", scenes.Serializer.ComponentTypes.Keys)}",
            fontSize: 12, color: "#9AA4B2");
        ui.Space("gap", 8);
        ui.Row("actions", row =>
        {
            row.Button("save", "Save to file", () =>
            {
                var scene = Active();
                var data = scenes.Serializer.ToData(scene.Name, scene.Render);
                File.WriteAllText(FilePath, EntitySerializer.Serialize(data));
                Console.WriteLine($"[Serialization] Saved {Count(data.World) + Count(data.UI)} entities to {FilePath}");
            });
            row.Button("load", "Load static copy", () =>
            {
                if (!File.Exists(FilePath))
                {
                    Console.WriteLine("[Serialization] Nothing saved yet.");
                    return;
                }
                var loaded = scenes.Serializer.ToRuntime(EntitySerializer.DeserializeScene(File.ReadAllText(FilePath)));
                ShowLive();
                var scene = Active();
                _hidden = (scene, scene.Render.WorldRoots.ToArray(), scene.Render.UIRoots.ToArray());
                scene.Render.Clear();
                loaded.AddTo(scene.Render);
                Console.WriteLine($"[Serialization] Showing a static copy of \"{loaded.Name}\" in {scene.Name}.");
            });
            row.Button("live", "Show live entities", ShowLive);
        });
    }

    private void ShowLive()
    {
        if (_hidden is not { } hidden) return;
        _hidden = null;
        hidden.Scene.Render.Clear();
        foreach (var root in hidden.World) hidden.Scene.Render.AddWorld(root);
        foreach (var root in hidden.UI) hidden.Scene.Render.AddUI(root);
    }

    private static int Count(IEnumerable<EntityData> entities) =>
        entities.Sum(e => 1 + Count(e.Children));
}
