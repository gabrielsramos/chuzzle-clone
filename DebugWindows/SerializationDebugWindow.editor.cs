using mgcore.Inspection;
using mgcore.Serialization;

namespace ChuzzleClone;

/// <summary>Round-trip test for mgcore serialization: save the shown entities, then load them back as a static copy.</summary>
[DebugWindow("Serialization")]
public sealed class SerializationDebugWindow : IDebugWindow
{
    private static string FilePath => Path.Combine(AppContext.BaseDirectory, "serialization-test.scene.json");

    public void Build(DebugWindowBuilder ui, DebugContext context)
    {
        var game = context.GetGame<Game1>();
        var serializer = new EntitySerializer(game.Content,
            warn: message => Console.WriteLine($"[Serialization] Warning: {message}"));

        ui.Label("title", "Serialization round trip", fontSize: 20, color: "#F4C95D");
        ui.Label("help", "Save writes the entities currently shown. Load replaces them with a static copy " +
            "read back from the file. Gameplay keeps running hidden until you show the live scene.", fontSize: 12);
        ui.Label("components", $"Registered components: {string.Join(", ", serializer.ComponentTypes.Keys)}",
            fontSize: 12, color: "#9AA4B2");
        ui.Space("gap", 8);
        ui.Row("actions", row =>
        {
            row.Button("save", "Save to file", () =>
            {
                var data = serializer.ToData(game.CurrentScene.ToString(), game.RenderScene);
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
                var loaded = serializer.ToRuntime(EntitySerializer.DeserializeScene(File.ReadAllText(FilePath)));
                game.ShowSerializedCopy(loaded);
                Console.WriteLine($"[Serialization] Showing static copy of \"{loaded.Name}\".");
            });
            row.Button("live", "Show live scene", () => game.ShowActiveScene());
        });
    }

    private static int Count(IEnumerable<EntityData> entities) =>
        entities.Sum(e => 1 + Count(e.Children));
}
