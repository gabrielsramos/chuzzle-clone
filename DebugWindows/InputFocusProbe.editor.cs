using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace ChuzzleClone;

/// <summary>
/// Temporary diagnostic for clicks lost inside mg-interface. Logs only when a value changes:
/// MonoGame's view of the left button, the physical button, and SDL's focus flags.
/// </summary>
internal static class InputFocusProbe
{
    private const uint SdlWindowInputFocus = 0x200;
    private const uint SdlWindowMouseFocus = 0x400;
    private const int VkLButton = 0x01;

    public static bool Enabled { get; set; }
    private static string? _last;

    public static void Update(Game game)
    {
        if (!Enabled) { _last = null; return; }
        var flags = SDL_GetWindowFlags(game.Window.Handle);
        var physical = OperatingSystem.IsWindows() && (GetAsyncKeyState(VkLButton) & 0x8000) != 0;
        var state = $"MonoGame button={Mouse.GetState().LeftButton}, physical button={(physical ? "Pressed" : "Released")}, " +
                    $"SDL mouse focus={(flags & SdlWindowMouseFocus) != 0}, SDL input focus={(flags & SdlWindowInputFocus) != 0}, " +
                    $"IsActive={game.IsActive}";
        if (state == _last) return;
        _last = state;
        Console.WriteLine($"[Input probe] {DateTime.Now:HH:mm:ss.fff} {state}");
    }

    [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)]
    private static extern uint SDL_GetWindowFlags(IntPtr window);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int key);
}
