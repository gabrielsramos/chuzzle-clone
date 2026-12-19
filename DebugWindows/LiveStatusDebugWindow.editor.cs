using mgcore.Inspection;

namespace ChuzzleClone;

/// <summary>Test for dynamic debug windows: rebuilt after its own controls and when the active scene changes.</summary>
[DebugWindow("Live status", Dynamic = true)]
public sealed class LiveStatusDebugWindow : IDebugWindow
{
    private int _clicks;
    private bool _extraLine;
    private bool _failNextBuild;
    private bool _subscribed;

    public void Build(DebugWindowBuilder ui, DebugContext context)
    {
        var game = context.GetGame<Game1>();
        if (!_subscribed)
        {
            // Game code asking for a rebuild: the instance lives for the whole run, so subscribe once.
            _subscribed = true;
            game.Scenes.ActiveChanged += (_, _) => context.Refresh<LiveStatusDebugWindow>();
        }
        if (_failNextBuild)
        {
            _failNextBuild = false;
            throw new InvalidOperationException("Test failure requested from the Live status window.");
        }

        ui.Label("title", "Live status", fontSize: 20, color: "#F4C95D");
        ui.Label("built", $"Built at {DateTime.Now:HH:mm:ss.fff}", fontSize: 12, color: "#9AA4B2");
        ui.Label("scene", $"Active scene: {game.Scenes.Active?.Name ?? "none"} (updates when you switch scenes)");
        ui.Label("clicks", $"Clicks: {_clicks}");
        ui.Row("buttons", row =>
        {
            row.Button("add", "+1", () => _clicks++);
            row.Button("reset", "Reset", () => _clicks = 0);
        });
        ui.Checkbox("extra", "Show an extra line", _extraLine, enabled => _extraLine = enabled);
        if (_extraLine) ui.Label("extra-line", "This line exists only while the checkbox is on.", color: "#F4C95D");
        ui.Space("fail-gap", 8);
        ui.Separator("fail-divider");
        ui.Button("fail", "Make the next rebuild fail", () => _failNextBuild = true);
        ui.Label("fail-help", "The rebuild right after this click fails: the window stays as it was and the error shows below. Any later click clears it.", fontSize: 12);
    }
}
