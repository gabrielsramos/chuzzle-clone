using mgcore.Inspection;
using ChuzzleClone.GameScripts;
using ChuzzleClone.GameScripts.Scenes;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;

namespace ChuzzleClone;

[DebugWindow("Animation")]
public sealed class AnimationDebugWindow : IDebugWindow
{
    public void Build(DebugWindowBuilder ui, DebugContext context)
    {
        var game = context.GetGame<Game1>();
        AnimationScene Animation() => game.Scenes.Get<AnimationScene>();
        // Resolve preview state in callbacks; the interface caches this window schema.
        ui.Label("title", "Ball animation preview", fontSize: 20, color: "#F4C95D");
        ui.Label("help", "Open the Animation scene using the Scenes window.", fontSize: 12);
        Section(ui, "animation", "Animation");
        ui.Row("animations", row =>
        {
            row.Button("idle", "Idle", () => Animation().StartAnimation(BallAnimations.Idle));
            row.Button("explode", "Explode", () => Animation().StartAnimation(BallAnimations.Exploding));
            row.Button("stop", "Stop", () => Animation().StopAnimation());
        });
        Section(ui, "playback", "Playback");
        ui.Row("playback", row =>
        {
            row.Button("play", "Play", () => Animation().IsPlaying = true);
            row.Button("pause", "Pause", () => Animation().IsPlaying = false);
        });
        Section(ui, "explosion", "Explosion settings");
        ui.Label("explosion-settings-help", "Changes apply on the next run. Current values are logged to the console.", fontSize: 12);
        ui.Label("explosion-speed-label", "Initial speed (px/s, ±33% variation)", fontSize: 12);
        ui.Row("explosion-speed", row =>
        {
            row.Button("explosion-speed-down", "−10", () => Animation().AdjustExplosionSpeed(-10f));
            row.Button("explosion-speed-up", "+10", () => Animation().AdjustExplosionSpeed(10f));
        });
        ui.Label("explosion-acceleration-label", "Acceleration (px/s²)", fontSize: 12);
        ui.Row("explosion-acceleration", row =>
        {
            row.Button("explosion-acceleration-down", "−100", () => Animation().AdjustExplosionAcceleration(-100f));
            row.Button("explosion-acceleration-up", "+100", () => Animation().AdjustExplosionAcceleration(100f));
        });
        ui.Label("explosion-duration-label", "Maximum duration (seconds, minimum 0.1)", fontSize: 12);
        ui.Row("explosion-duration", row =>
        {
            row.Button("explosion-duration-down", "−0.1", () => Animation().AdjustExplosionDuration(-0.1f));
            row.Button("explosion-duration-up", "+0.1", () => Animation().AdjustExplosionDuration(0.1f));
        });
        Section(ui, "scale", "Ball scale");
        ui.Row("scale-buttons", row =>
        {
            row.Button("scale-reset", "1×", () => Animation().SetPreviewScale(Vector2.One));
            row.Button("scale-double", "2×", () => Animation().SetPreviewScale(new Vector2(2f)));
            row.Button("scale-half", "0.5×", () => Animation().SetPreviewScale(new Vector2(0.5f)));
            row.Button("scale-wide", "2× wide", () => Animation().SetPreviewScale(new Vector2(2f, 1f)));
            row.Button("scale-flip", "Flip X", () => Animation().SetPreviewScale(new Vector2(-1f, 1f)));
        });
        ui.Label("scale-help", "Scales the ball sprite only; explosion fragments are children and keep their own size.", fontSize: 12);
        Section(ui, "sprite-preview", "Sprite-sheet preview");
        ui.Button("reset", "Reset to first frame", () => Animation().Reset());
        ui.Row("frames", row =>
        {
            row.Button("previous", "Previous frame", () => Animation().StepFrame(-1));
            row.Button("next", "Next frame", () => Animation().StepFrame(1));
        });
        ui.Label("step-help", "Stepping and Reset return to sprite-sheet preview. Stepping pauses; Reset keeps the playback state.", fontSize: 12);
        ui.Row("speed", row =>
        {
            row.Button("slower", "Half speed", () => Animation().ChangeSpeed(0.5));
            row.Button("faster", "Double speed", () => Animation().ChangeSpeed(2));
        });
        ui.Label("speed-help", "Sprite-sheet preview only: starts at 1.6 seconds/frame. Range: 0.5–40 frames/sec.", fontSize: 12);
        Section(ui, "settings-actions", "Settings actions");
        ui.Row("settings-actions", row =>
        {
            row.Button("copy-settings", "Copy settings", () => CopySettings(Animation().ExportSettings()));
            row.Button("explosion-defaults", "Restore defaults", () => Animation().RestoreExplosionDefaults());
        });
        ui.Label("defaults-help", "Restore defaults resets explosion settings only. Copy includes sprite preview speed.", fontSize: 12);
    }

    private static void Section(DebugWindowBuilder ui, string id, string title)
    {
        ui.Space(id + "-space", 8);
        ui.Separator(id + "-divider");
        ui.Label(id + "-heading", title, fontSize: 16, color: "#F4C95D");
    }

    private static void CopySettings(string text)
    {
        try
        {
            if (SDL_SetClipboardText(text) != 0)
            {
                Console.WriteLine("[Animation preview] Could not copy settings: " +
                    Marshal.PtrToStringUTF8(SDL_GetError()));
                Console.WriteLine(text);
                return;
            }
            Console.WriteLine("[Animation preview] Settings copied to clipboard.");
        }
        catch (Exception exception) when (exception is DllNotFoundException or EntryPointNotFoundException)
        {
            Console.WriteLine($"[Animation preview] Clipboard unavailable: {exception.Message}");
            Console.WriteLine(text);
        }
    }

    [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)]
    private static extern int SDL_SetClipboardText([MarshalAs(UnmanagedType.LPUTF8Str)] string text);

    [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr SDL_GetError();
}
