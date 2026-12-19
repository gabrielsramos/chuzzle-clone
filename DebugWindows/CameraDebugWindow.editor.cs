using Microsoft.Xna.Framework;
using mgcore.Inspection;
using mgcore.Rendering;

namespace ChuzzleClone;

/// <summary>Test controls for the active scene's camera. Grid dragging assumes the default view, so reset before playing.</summary>
[DebugWindow("Camera")]
public sealed class CameraDebugWindow : IDebugWindow
{
    public void Build(DebugWindowBuilder ui, DebugContext context)
    {
        var game = context.GetGame<Game1>();
        Camera Cam() => (game.Scenes.Active ?? throw new InvalidOperationException("No active scene yet.")).Camera;
        void Move(float x, float y) { Cam().Position += new Vector2(x, y); Log(Cam()); }

        ui.Label("title", "Camera", fontSize: 20, color: "#F4C95D");
        ui.Label("help", "Moves the active scene's camera; each scene has its own. Ball dragging still uses screen coordinates, so Reset before playing.", fontSize: 12);
        ui.Space("gap", 8);
        ui.Label("move-label", "Move camera (world units; content moves the other way)", fontSize: 12);
        ui.Row("move", row =>
        {
            row.Button("left", "←", () => Move(-50, 0));
            row.Button("right", "→", () => Move(50, 0));
            row.Button("up", "↑", () => Move(0, -50));
            row.Button("down", "↓", () => Move(0, 50));
        });
        ui.Label("pan-label", "Pan (screen pixels; content moves with it, like dragging)", fontSize: 12);
        ui.Row("pan", row =>
        {
            row.Button("pan-right", "Pan content →", () => { Cam().Pan(new Vector2(100, 0)); Log(Cam()); });
            row.Button("pan-down", "Pan content ↓", () => { Cam().Pan(new Vector2(0, 100)); Log(Cam()); });
        });
        ui.Label("zoom-label", "Zoom around the viewport center or its top-left corner", fontSize: 12);
        ui.Row("zoom", row =>
        {
            row.Button("zoom-in", "Zoom in", () => { Cam().ZoomAt(1.25f, Cam().ViewportSize / 2f); Log(Cam()); });
            row.Button("zoom-out", "Zoom out", () => { Cam().ZoomAt(0.8f, Cam().ViewportSize / 2f); Log(Cam()); });
            row.Button("zoom-corner", "Zoom in at top-left", () => { Cam().ZoomAt(1.25f, Vector2.Zero); Log(Cam()); });
        });
        ui.Space("reset-gap", 8);
        ui.Row("other", row =>
        {
            row.Button("reset", "Reset", () => { Cam().Reset(); Log(Cam()); });
            row.Button("log", "Log view", () => Log(Cam()));
        });
    }

    private static void Log(Camera camera)
    {
        var center = camera.ViewportSize / 2f;
        var roundTrip = camera.WorldToScreen(camera.ScreenToWorld(center));
        Console.WriteLine($"[Camera] position {camera.Position.X:0.##}, {camera.Position.Y:0.##}; zoom {camera.Zoom:0.###}; " +
            $"visible {camera.VisibleArea}; screen center -> world {camera.ScreenToWorld(center)} -> screen {roundTrip}");
    }
}
