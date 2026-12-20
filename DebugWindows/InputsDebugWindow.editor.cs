using ChuzzleClone.GameScripts;
using mgcore.Inspection;

namespace ChuzzleClone;

/// <summary>Test for text, number and select controls in a dynamic window: the summary shows confirmed values.</summary>
[DebugWindow("Inputs", Dynamic = true)]
public sealed class InputsDebugWindow : IDebugWindow
{
    private string _name = "Tree";
    private int _count = 3;
    private double _speed = 1.5;
    private int _color = -1;

    public void Build(DebugWindowBuilder ui, DebugContext context)
    {
        var colors = Enum.GetNames<BallColor>();
        ui.Label("title", "Input controls", fontSize: 20, color: "#F4C95D");
        ui.Label("summary", $"Confirmed: name \"{_name}\", count {_count}, speed {_speed:0.##}, color " +
            (_color >= 0 ? colors[_color] : "none"), fontSize: 12, color: "#9AA4B2");
        ui.Space("gap", 8);
        ui.TextInput("name", "Name (Enter or click away to send, Escape to revert; max 16)", _name,
            text => { _name = text; Log($"name = \"{text}\""); }, placeholder: "Entity name", maxLength: 16);
        ui.IntInput("count", "Count (1 to 10, whole numbers)", _count,
            value => { _count = value; Log($"count = {value}"); }, min: 1, max: 10);
        ui.NumberInput("speed", "Speed (0 to 5, step 0.25)", _speed,
            value => { _speed = value; Log($"speed = {value}"); }, min: 0, max: 5, step: 0.25);
        ui.Select("color", "Color", colors, _color,
            index => { _color = index; Log($"color = {colors[index]}"); });
        ui.Row("inline", row =>
        {
            row.IntInput("inline-count", "In a row", _count, value => { _count = value; Log($"count = {value}"); },
                min: 1, max: 10);
            row.Button("inline-reset", "Reset all", () => { _name = "Tree"; _count = 3; _speed = 1.5; _color = -1; });
        });
    }

    private static void Log(string message) => Console.WriteLine($"[Inputs] {message}");
}

/// <summary>Same controls in a window that is built once: values update in place, labels do not.</summary>
[DebugWindow("Inputs (static)")]
public sealed class StaticInputsDebugWindow : IDebugWindow
{
    public void Build(DebugWindowBuilder ui, DebugContext context)
    {
        ui.Label("help", "Built once per run: the fields keep the confirmed value, but this label never changes.", fontSize: 12);
        ui.TextInput("note", "Note", "", text => Console.WriteLine($"[Inputs static] note = \"{text}\""));
        ui.IntInput("level", "Level (0 to 99)", 0, value => Console.WriteLine($"[Inputs static] level = {value}"), min: 0, max: 99);
        ui.Select("mode", "Mode", ["Easy", "Normal", "Hard"], 1,
            index => Console.WriteLine($"[Inputs static] mode = {index}"));
    }
}
