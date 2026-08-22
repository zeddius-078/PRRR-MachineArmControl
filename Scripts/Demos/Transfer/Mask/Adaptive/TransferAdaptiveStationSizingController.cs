using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Visual-only sizing lab for TransferMaskDemo stations. It never moves station
/// roots and therefore cannot alter TCP, route, path, or wafer placement data.
/// </summary>
public partial class TransferAdaptiveStationSizingController : Node
{
    [ExportGroup("Scene bindings")]
    [Export] public Node StationsRoot { get; set; }
    [Export] public Node DisplayStationsRoot { get; set; }
    [Export] public Node LayerSwitchersRoot { get; set; }
    [Export] public HSlider TargetSizeSlider { get; set; }
    [Export] public Label RequestedSizeLabel { get; set; }
    [Export] public Label LayoutStatusLabel { get; set; }

    [ExportGroup("Sizing constraints")]
    [Export(PropertyHint.Range, "80,120,1")]
    public float RequestedStationSize { get; set; } = 120f;
    [Export(PropertyHint.Range, "40,120,1")]
    public float MinimumStationSize { get; set; } = 80f;
    [Export(PropertyHint.Range, "80,160,1")]
    public float MaximumStationSize { get; set; } = 120f;
    [Export(PropertyHint.Range, "0,32,1")]
    public float MinimumVisualGap { get; set; } = 8f;
    [Export(PropertyHint.Range, "0,32,1")]
    public float LayerTabGap { get; set; } = 7f;
    [Export(PropertyHint.Range, "0.001,2,0.001")]
    public float CoincidentLayerTolerance { get; set; } = 0.1f;
    [Export] public Godot.Collections.Array<TransferStationSizeOverride> SizeOverrides { get; set; } = new();

    public string LastDiagnostic { get; private set; } = string.Empty;

    private sealed class StationVisualEntry
    {
        public string Name;
        public Node2D Root;
        public Sprite2D Visual;
        public Label Label;
        public Vector2 TextureSize;
        public Vector2 OriginalVisualScale;
        public Vector2 OriginalLabelPosition;
        public Vector2 OriginalLabelSize;
        public float OriginalLabelRotation;
        public float RequestedSize;
        public float EffectiveSize;
    }

    private readonly List<StationVisualEntry> _entries = new();
    private readonly Dictionary<Node2D, StationVisualEntry> _entryByRoot = new();
    private bool _ready;

    public override void _Ready()
    {
        if (!TryBuildEntries(out string error))
        {
            LastDiagnostic = error;
            GD.PushError($"[AdaptiveStationSizing] {error}");
            UpdateStatusLabel(error);
            return;
        }

        if (TargetSizeSlider != null)
        {
            TargetSizeSlider.MinValue = MinimumStationSize;
            TargetSizeSlider.MaxValue = MaximumStationSize;
            TargetSizeSlider.SetValueNoSignal(RequestedStationSize);
            TargetSizeSlider.ValueChanged += OnRequestedSizeChanged;
        }

        _ready = true;
        ApplyLayout();
    }

    public override void _ExitTree()
    {
        if (TargetSizeSlider != null)
            TargetSizeSlider.ValueChanged -= OnRequestedSizeChanged;
    }

    public bool SetRequestedSize(float size)
    {
        if (!float.IsFinite(size))
            return false;

        RequestedStationSize = Mathf.Clamp(
            size,
            MinimumStationSize,
            MaximumStationSize);
        TargetSizeSlider?.SetValueNoSignal(RequestedStationSize);
        return ApplyLayout();
    }

    public float GetEffectiveSize(StringName stationName)
    {
        StationVisualEntry entry = _entries.FirstOrDefault(
            candidate => candidate.Name == stationName.ToString());
        return entry?.EffectiveSize ?? float.NaN;
    }

    public float GetRequestedSize(StringName stationName)
    {
        StationVisualEntry entry = _entries.FirstOrDefault(
            candidate => candidate.Name == stationName.ToString());
        return entry?.RequestedSize ?? float.NaN;
    }

    public Vector2 GetOriginalVisualScale(StringName stationName)
    {
        StationVisualEntry entry = _entries.FirstOrDefault(
            candidate => candidate.Name == stationName.ToString());
        return entry?.OriginalVisualScale ?? Vector2.Zero;
    }

    public Vector2 GetOriginalLabelPosition(StringName stationName)
    {
        StationVisualEntry entry = _entries.FirstOrDefault(
            candidate => candidate.Name == stationName.ToString());
        return entry?.OriginalLabelPosition ?? Vector2.Zero;
    }

    public Vector2 GetOriginalLabelSize(StringName stationName)
    {
        StationVisualEntry entry = _entries.FirstOrDefault(
            candidate => candidate.Name == stationName.ToString());
        return entry?.OriginalLabelSize ?? Vector2.Zero;
    }

    public float GetOriginalLabelRotation(StringName stationName)
    {
        StationVisualEntry entry = _entries.FirstOrDefault(
            candidate => candidate.Name == stationName.ToString());
        return entry?.OriginalLabelRotation ?? 0f;
    }

    public IReadOnlyList<StringName> GetStationVisualNames()
    {
        return _entries
            .Select(entry => new StringName(entry.Name))
            .ToArray();
    }

    public string GetNearestStationSummary(StringName stationName)
    {
        StationVisualEntry entry = _entries.FirstOrDefault(
            candidate => candidate.Name == stationName.ToString());
        if (entry == null)
            return "无可用视觉节点";

        StationVisualEntry nearest = _entries
            .Where(candidate => candidate != entry)
            .OrderBy(candidate => candidate.Visual.GlobalPosition.DistanceTo(
                entry.Visual.GlobalPosition))
            .FirstOrDefault();
        if (nearest == null)
            return "无相邻工位";

        float distance = entry.Visual.GlobalPosition.DistanceTo(
            nearest.Visual.GlobalPosition);
        return $"{nearest.Name}，中心距 {distance:F2} px";
    }

    public string GetVisualConflictSummary(StringName stationName)
    {
        StationVisualEntry entry = _entries.FirstOrDefault(
            candidate => candidate.Name == stationName.ToString());
        if (entry == null)
            return "未参与尺寸适配";

        List<string> conflicts = new();
        foreach (StationVisualEntry candidate in _entries)
        {
            if (candidate == entry)
                continue;

            float centerDistance = candidate.Visual.GlobalPosition.DistanceTo(
                entry.Visual.GlobalPosition);
            if (centerDistance <= CoincidentLayerTolerance)
            {
                conflicts.Add($"{candidate.Name}（同位互斥显示层）");
                continue;
            }

            if (TransferAdaptiveStationSizing.OverlapsWithGap(
                    new TransferStationVisualFootprint(
                        entry.Visual.GlobalPosition,
                        entry.Visual.GlobalRotation,
                        entry.EffectiveSize),
                    new TransferStationVisualFootprint(
                        candidate.Visual.GlobalPosition,
                        candidate.Visual.GlobalRotation,
                        candidate.EffectiveSize),
                    MinimumVisualGap))
            {
                conflicts.Add(candidate.Name);
            }
        }

        return conflicts.Count == 0
            ? "无视觉冲突"
            : string.Join("，", conflicts);
    }

    public bool ApplyLayout()
    {
        if (!_ready)
            return false;

        if (!ValidateConfiguration(out string configurationError))
        {
            LastDiagnostic = configurationError;
            UpdateStatusLabel(configurationError);
            return false;
        }

        Dictionary<string, float> overrides = BuildOverrideMap();
        foreach (StationVisualEntry entry in _entries)
        {
            entry.RequestedSize = overrides.TryGetValue(entry.Name, out float value)
                ? Mathf.Clamp(value, MinimumStationSize, MaximumStationSize)
                : Mathf.Clamp(
                    RequestedStationSize,
                    MinimumStationSize,
                    MaximumStationSize);
            entry.EffectiveSize = entry.RequestedSize;
        }

        int maximumPasses = Mathf.Max(_entries.Count * 2, 1);
        for (int pass = 0; pass < maximumPasses; pass++)
        {
            bool changed = false;
            for (int firstIndex = 0; firstIndex < _entries.Count; firstIndex++)
            {
                for (int secondIndex = firstIndex + 1;
                     secondIndex < _entries.Count;
                     secondIndex++)
                {
                    StationVisualEntry first = _entries[firstIndex];
                    StationVisualEntry second = _entries[secondIndex];
                    if (first.Visual.GlobalPosition.DistanceTo(
                            second.Visual.GlobalPosition) <=
                        CoincidentLayerTolerance)
                    {
                        continue;
                    }

                    if (!TransferAdaptiveStationSizing.TryFitPair(
                            first.Visual.GlobalPosition,
                            first.Visual.GlobalRotation,
                            first.EffectiveSize,
                            second.Visual.GlobalPosition,
                            second.Visual.GlobalRotation,
                            second.EffectiveSize,
                            MinimumStationSize,
                            MinimumVisualGap,
                            out TransferStationPairFit fit))
                    {
                        string error =
                            $"最小尺寸仍冲突：{first.Name} 与 {second.Name}；" +
                            $"中心距={first.Visual.GlobalPosition.DistanceTo(second.Visual.GlobalPosition):F2}px，" +
                            $"最小尺寸={MinimumStationSize:F0}px，间隙={MinimumVisualGap:F0}px。";
                        LastDiagnostic = error;
                        UpdateStatusLabel(error);
                        return false;
                    }

                    if (!fit.WasReduced)
                        continue;

                    if (fit.FirstSize < first.EffectiveSize - 0.001f ||
                        fit.SecondSize < second.EffectiveSize - 0.001f)
                    {
                        first.EffectiveSize = Mathf.Min(
                            first.EffectiveSize,
                            fit.FirstSize);
                        second.EffectiveSize = Mathf.Min(
                            second.EffectiveSize,
                            fit.SecondSize);
                        changed = true;
                    }
                }
            }

            if (!changed)
                break;
        }

        foreach (StationVisualEntry entry in _entries)
            ApplyEntryVisual(entry);
        RefreshLayerTabAnchors();
        LastDiagnostic = BuildStatusText();
        UpdateStatusLabel(LastDiagnostic);
        if (RequestedSizeLabel != null)
        {
            RequestedSizeLabel.Text =
                $"请求尺寸 / Requested: {RequestedStationSize:F0} px";
        }
        return true;
    }

    private void OnRequestedSizeChanged(double value)
    {
        SetRequestedSize((float)value);
    }

    private bool TryBuildEntries(out string error)
    {
        _entries.Clear();
        _entryByRoot.Clear();
        if (StationsRoot == null)
        {
            error = "StationsRoot 未绑定。";
            return false;
        }

        AddEntriesFrom(StationsRoot);
        if (DisplayStationsRoot != null)
            AddEntriesFrom(DisplayStationsRoot);

        if (_entries.Count == 0)
        {
            error = "未找到包含 Visual 的工位节点。";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private void AddEntriesFrom(Node root)
    {
        foreach (Node child in root.GetChildren())
        {
            if (child is not Node2D stationRoot)
                continue;

            Sprite2D visual = stationRoot.GetNodeOrNull<Sprite2D>("Visual");
            Label label = stationRoot.GetNodeOrNull<Label>("NameLabel");
            Vector2 textureSize = visual?.Texture?.GetSize() ?? Vector2.Zero;
            if (visual == null || textureSize.X <= 0f || textureSize.Y <= 0f)
                continue;

            StationVisualEntry entry = new()
            {
                Name = stationRoot.Name.ToString(),
                Root = stationRoot,
                Visual = visual,
                Label = label,
                TextureSize = textureSize,
                OriginalVisualScale = visual.Scale,
                OriginalLabelPosition = label?.Position ?? Vector2.Zero,
                OriginalLabelSize = label?.Size ?? Vector2.Zero,
                OriginalLabelRotation = label?.Rotation ?? 0f
            };
            _entries.Add(entry);
            _entryByRoot[stationRoot] = entry;
        }
    }

    private void ApplyEntryVisual(StationVisualEntry entry)
    {
        float scaleX = entry.EffectiveSize / entry.TextureSize.X;
        float scaleY = entry.EffectiveSize / entry.TextureSize.Y;
        entry.Visual.Scale = new Vector2(
            Mathf.Sign(entry.OriginalVisualScale.X) * scaleX,
            Mathf.Sign(entry.OriginalVisualScale.Y) * scaleY);

        if (entry.Label == null)
            return;

        float half = entry.EffectiveSize * 0.5f;
        entry.Label.OffsetLeft = -half;
        entry.Label.OffsetTop = -half;
        entry.Label.OffsetRight = half;
        entry.Label.OffsetBottom = half;
    }

    private void RefreshLayerTabAnchors()
    {
        if (LayerSwitchersRoot == null)
            return;

        foreach (Node child in LayerSwitchersRoot.GetChildren())
        {
            if (child is not TransferStationLayerSwitcher switcher ||
                switcher.UpperStation == null ||
                !_entryByRoot.TryGetValue(
                    switcher.UpperStation,
                    out StationVisualEntry entry))
            {
                continue;
            }

            float rotation = entry.Visual.GlobalRotation;
            float halfAabbWidth = entry.EffectiveSize * 0.5f *
                (Mathf.Abs(Mathf.Cos(rotation)) +
                 Mathf.Abs(Mathf.Sin(rotation)));
            float width = Mathf.Max(switcher.Size.X, switcher.CustomMinimumSize.X);
            float height = Mathf.Max(switcher.Size.Y, switcher.CustomMinimumSize.Y);
            Vector2 center = entry.Visual.GlobalPosition;
            switcher.GlobalPosition = new Vector2(
                center.X - halfAabbWidth - LayerTabGap - width,
                center.Y - height * 0.5f);
        }
    }

    private Dictionary<string, float> BuildOverrideMap()
    {
        Dictionary<string, float> values = new(StringComparer.Ordinal);
        foreach (TransferStationSizeOverride sizeOverride in SizeOverrides)
        {
            if (sizeOverride == null || sizeOverride.StationName.IsEmpty)
                continue;
            values[sizeOverride.StationName.ToString()] = sizeOverride.RequestedSize;
        }
        return values;
    }

    private bool ValidateConfiguration(out string error)
    {
        if (!float.IsFinite(MinimumStationSize) ||
            !float.IsFinite(MaximumStationSize) ||
            !float.IsFinite(RequestedStationSize) ||
            !float.IsFinite(MinimumVisualGap) ||
            MinimumStationSize <= 0f ||
            MaximumStationSize < MinimumStationSize ||
            MinimumVisualGap < 0f)
        {
            error = "工位尺寸或最小间隙配置无效。";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private string BuildStatusText()
    {
        string fitted = string.Join(
            "，",
            _entries
                .Where(entry => entry.EffectiveSize < entry.RequestedSize - 0.05f)
                .Select(entry =>
                    $"{entry.Name} {entry.RequestedSize:F1}→{entry.EffectiveSize:F1}px"));
        return string.IsNullOrEmpty(fitted)
            ? "所有工位采用请求尺寸；物理中心、路径与TCP未改变。"
            : $"自动避让：{fitted}\n仅缩放视觉外框；物理中心、路径与TCP未改变。";
    }

    private void UpdateStatusLabel(string text)
    {
        if (LayoutStatusLabel != null)
            LayoutStatusLabel.Text = text;
    }
}
