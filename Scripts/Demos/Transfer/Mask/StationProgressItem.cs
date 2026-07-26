using Godot;

[GlobalClass]
public partial class StationProgressItem : Control
{
    private static readonly StringName ThemeType = "StationProgressItem";

    [Export] public Label StationLabel { get; set; }
    [Export] public Label PhaseLabel { get; set; }
    [Export] public Label StateLabel { get; set; }

    private StationProgressState _state;
    private float _progress;

    public void SetData(
        int stepIndex,
        TransferStationId station,
        TransferPathPhase phase,
        StationProgressState state,
        float progress)
    {
        _state = state;
        _progress = Mathf.Clamp(progress, 0f, 1f);

        if (StationLabel != null)
            StationLabel.Text = $"{stepIndex + 1:D2}  {station}";
        if (PhaseLabel != null)
            PhaseLabel.Text = PhaseName(phase);
        if (StateLabel != null)
            StateLabel.Text = StateName(state);

        QueueRedraw();
    }

    public override void _Draw()
    {
        float centerX = GetThemeConstant("indicator_center_x", ThemeType);
        float centerY = GetThemeConstant("indicator_center_y", ThemeType);
        float radius = GetThemeConstant("indicator_radius", ThemeType);
        float width = GetThemeConstant("indicator_width", ThemeType);
        int arcPoints = Mathf.Max(GetThemeConstant("arc_points", ThemeType), 8);
        float startAngle = Mathf.DegToRad(GetThemeConstant("arc_start_degrees", ThemeType));
        Vector2 center = new(centerX, centerY);

        Color neutral = GetThemeColor("neutral_color", ThemeType);
        Color active = GetThemeColor("in_progress_color", ThemeType);
        Color completed = GetThemeColor("completed_color", ThemeType);
        Color check = GetThemeColor("check_color", ThemeType);

        switch (_state)
        {
            case StationProgressState.InProgress:
                DrawArc(center, radius, 0f, Mathf.Tau, arcPoints, neutral, width, true);
                DrawArc(center, radius, startAngle, startAngle + Mathf.Tau * _progress, arcPoints, active, width, true);
                break;

            case StationProgressState.Completed:
            case StationProgressState.Dwelling:
                DrawCircle(center, radius, completed);
                DrawCheck(center, radius, check);
                if (_state == StationProgressState.Dwelling)
                {
                    float dwellingGap = GetThemeConstant("dwelling_ring_gap", ThemeType);
                    DrawArc(center, radius + dwellingGap, 0f, Mathf.Tau, arcPoints, active, width, true);
                }
                break;

            default:
                DrawArc(center, radius, 0f, Mathf.Tau, arcPoints, neutral, width, true);
                break;
        }
    }

    private void DrawCheck(Vector2 center, float radius, Color color)
    {
        float spanPercent = GetThemeConstant("check_span_percent", ThemeType);
        float dropPercent = GetThemeConstant("check_drop_percent", ThemeType);
        float width = GetThemeConstant("check_width", ThemeType);
        float span = radius * spanPercent / 100f;
        float drop = radius * dropPercent / 100f;
        Vector2 left = center + new Vector2(-span, 0f);
        Vector2 middle = center + new Vector2(-span * 0.2f, drop);
        Vector2 right = center + new Vector2(span, -drop);
        DrawLine(left, middle, color, width, true);
        DrawLine(middle, right, color, width, true);
    }

    private static string PhaseName(TransferPathPhase phase) => phase switch
    {
        TransferPathPhase.Inbound => "Inbound",
        TransferPathPhase.Return => "Return",
        _ => "Shuttle"
    };

    private static string StateName(StationProgressState state) => state switch
    {
        StationProgressState.InProgress => "Transferring",
        StationProgressState.Completed => "Completed",
        StationProgressState.Dwelling => "Dwelling",
        _ => "Not reached"
    };
}
