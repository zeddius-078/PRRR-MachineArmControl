using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public enum TransferParameterChangeClass
{
    VisualOnly,
    RequiresIdleRebuild,
    RequiresSceneReload,
    DerivedReadOnly
}

public static class TransferParameterChangeClassText
{
    public static string ToDisplayText(this TransferParameterChangeClass value)
    {
        return value switch
        {
            TransferParameterChangeClass.VisualOnly => "即时视觉",
            TransferParameterChangeClass.RequiresIdleRebuild => "空闲重建",
            TransferParameterChangeClass.RequiresSceneReload => "重启/重载",
            _ => "派生只读"
        };
    }
}

public sealed class TransferParameterDescriptor
{
    public string Id { get; }
    public string GroupId { get; }
    public string DisplayName { get; }
    public string ConfigValue { get; }
    public string Unit { get; }
    public string Source { get; }
    public TransferParameterChangeClass ChangeClass { get; }
    public string ImpactChain { get; }
    public IReadOnlyList<string> References { get; }

    private readonly Func<string> _runtimeValueProvider;

    public TransferParameterDescriptor(
        string id,
        string groupId,
        string displayName,
        string configValue,
        string unit,
        string source,
        TransferParameterChangeClass changeClass,
        string impactChain,
        IEnumerable<string> references = null,
        Func<string> runtimeValueProvider = null)
    {
        Id = id ?? string.Empty;
        GroupId = groupId ?? string.Empty;
        DisplayName = displayName ?? string.Empty;
        ConfigValue = configValue ?? "—";
        Unit = unit ?? string.Empty;
        Source = source ?? string.Empty;
        ChangeClass = changeClass;
        ImpactChain = impactChain ?? string.Empty;
        References = (references ?? Array.Empty<string>())
            .Where(reference => !string.IsNullOrWhiteSpace(reference))
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        _runtimeValueProvider = runtimeValueProvider;
    }

    public string ReadRuntimeValue()
    {
        if (_runtimeValueProvider == null)
            return "—";

        try
        {
            return _runtimeValueProvider() ?? "—";
        }
        catch (Exception exception)
        {
            return $"不可用：{exception.GetType().Name}";
        }
    }
}

public sealed class TransferParameterCategory
{
    public string Id { get; }
    public string ParentId { get; }
    public string DisplayName { get; }
    public string Summary { get; }
    public IReadOnlyList<TransferParameterDescriptor> Parameters => _parameters;

    private readonly List<TransferParameterDescriptor> _parameters = new();

    public TransferParameterCategory(
        string id,
        string displayName,
        string summary,
        string parentId = "")
    {
        Id = id ?? string.Empty;
        ParentId = parentId ?? string.Empty;
        DisplayName = displayName ?? string.Empty;
        Summary = summary ?? string.Empty;
    }

    public TransferParameterCategory Add(TransferParameterDescriptor descriptor)
    {
        if (descriptor != null)
            _parameters.Add(descriptor);
        return this;
    }
}

public sealed class TransferParameterCatalog
{
    public IReadOnlyList<TransferParameterCategory> Categories => _categories;

    private readonly List<TransferParameterCategory> _categories = new();
    private readonly Dictionary<string, TransferParameterCategory> _byId =
        new(StringComparer.Ordinal);

    public TransferParameterCategory AddCategory(
        string id,
        string displayName,
        string summary,
        string parentId = "")
    {
        TransferParameterCategory category = new(
            id,
            displayName,
            summary,
            parentId);
        _categories.Add(category);
        _byId[id] = category;
        return category;
    }

    public bool TryGetCategory(
        string id,
        out TransferParameterCategory category)
    {
        return _byId.TryGetValue(id ?? string.Empty, out category);
    }
}

public sealed class TransferParameterRuntimeContext
{
    public TransferProgressSnapshot LatestSnapshot { get; set; }
}

public sealed class TransferParameterCatalogSource
{
    public TransferMaskDemoController Demo { get; init; }
    public TransferAdaptiveStationSizingController Sizing { get; init; }
    public Node DisplayStationsRoot { get; init; }
    public Node LayerSwitchersRoot { get; init; }
    public Node SceneAssetsRoot { get; init; }
    public Node CalibrationRoot { get; init; }
    public Node EquipmentRoot { get; init; }
    public TransferParameterRuntimeContext Runtime { get; init; }
}
