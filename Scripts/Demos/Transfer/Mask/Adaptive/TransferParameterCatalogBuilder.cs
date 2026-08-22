using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public static class TransferParameterCatalogBuilder
{
    private const string StationPositionImpact =
        "Station.GlobalPosition → TCP目标 / Mask放置点 → " +
        "StationMotionPlanner → Path端点校验 → Arm1或Arm2关节轨迹";

    public static bool TryBuild(
        TransferParameterCatalogSource source,
        out TransferParameterCatalog catalog,
        out string error)
    {
        catalog = null;
        if (source?.Demo == null ||
            source.Sizing == null ||
            source.Demo.StationsRoot == null ||
            source.Demo.PathsRoot == null)
        {
            error = "参数目录缺少 Demo、Sizing、StationsRoot 或 PathsRoot 绑定。";
            return false;
        }

        TransferParameterCatalog result = new();
        AddOverview(result, source);
        AddSceneAssets(result, source);
        AddStations(result, source);
        AddArm(result, source, TransferArmId.Arm1);
        AddArm(result, source, TransferArmId.Arm2);
        AddCalibration(result, source);
        AddPaths(result, source);
        AddRoutes(result, source);
        AddTimingAndConstraints(result, source);
        AddRuntime(result, source);

        catalog = result;
        error = string.Empty;
        return true;
    }

    private static void AddOverview(
        TransferParameterCatalog catalog,
        TransferParameterCatalogSource source)
    {
        TransferMaskDemoController demo = source.Demo;
        int physicalCount = demo.StationsRoot.GetChildCount();
        int displayCount = source.DisplayStationsRoot?.GetChildCount() ?? 0;
        int pathCount = demo.PathsRoot.GetChildren()
            .OfType<TransferPathEdge>()
            .Count();
        TransferParameterCategory category = catalog.AddCategory(
            "overview",
            "概览 / Overview",
            "Adaptive Station Demo 的配置边界、对象数量和运行状态。所有条目只读。")
            .Add(Descriptor(
                "overview.scene",
                "overview",
                "场景实例",
                SafePath(demo),
                string.Empty,
                "AdaptiveStationDemo/TransferMaskDemo",
                TransferParameterChangeClass.RequiresSceneReload,
                "PackedScene实例 → 所有工位、路径、机械臂与控制器"))
            .Add(Descriptor(
                "overview.station_count",
                "overview",
                "传输工位数量",
                physicalCount.ToString(),
                "个",
                SafePath(demo.StationsRoot),
                TransferParameterChangeClass.DerivedReadOnly,
                "StationsRoot子节点 → 工位能力与任务可达性"))
            .Add(Descriptor(
                "overview.display_station_count",
                "overview",
                "仅显示层工位数量",
                displayCount.ToString(),
                "个",
                SafePath(source.DisplayStationsRoot),
                TransferParameterChangeClass.DerivedReadOnly,
                "StationLayerVisuals → 层级页签显示，不进入路线"))
            .Add(Descriptor(
                "overview.path_count",
                "overview",
                "Path2D数量",
                pathCount.ToString(),
                "条",
                SafePath(demo.PathsRoot),
                TransferParameterChangeClass.DerivedReadOnly,
                "TransferPaths → 路径端点与路线可执行性"))
            .Add(Descriptor(
                "overview.route_count",
                "overview",
                "路线数量",
                (demo.Routes?.Count ?? 0).ToString(),
                "条",
                $"{SafePath(demo)}.Routes",
                TransferParameterChangeClass.RequiresSceneReload,
                "RouteDefinition → 步骤顺序、执行臂、进度列表"))
            .Add(Descriptor(
                "overview.viewport",
                "overview",
                "当前Viewport尺寸",
                "由Project Settings与窗口决定",
                "px",
                "Viewport.VisibleRect",
                TransferParameterChangeClass.DerivedReadOnly,
                "Viewport → CanvasLayer弹窗与实验画布",
                runtimeValueProvider: () =>
                    FormatVector(demo.GetViewport().GetVisibleRect().Size)))
            .Add(Descriptor(
                "overview.running",
                "overview",
                "运行状态",
                "状态机派生",
                string.Empty,
                "TransferProgressSnapshot",
                TransferParameterChangeClass.DerivedReadOnly,
                "Controller状态机 → 当前机械臂与UI进度",
                runtimeValueProvider: () => FormatRunState(source.Runtime?.LatestSnapshot)))
            .Add(Descriptor(
                "overview.adaptive_requested_size",
                "overview",
                "Adaptive全局请求尺寸",
                FormatNumber(source.Sizing.RequestedStationSize),
                "px",
                "TransferAdaptiveStationSizingController.RequestedStationSize",
                TransferParameterChangeClass.VisualOnly,
                "全局请求尺寸 → 每工位Override → 冲突适配 → Visual.Scale",
                runtimeValueProvider: () =>
                    FormatNumber(source.Sizing.RequestedStationSize)))
            .Add(Descriptor(
                "overview.adaptive_size_range",
                "overview",
                "Adaptive尺寸范围",
                $"{source.Sizing.MinimumStationSize:F0}–" +
                $"{source.Sizing.MaximumStationSize:F0}",
                "px",
                "TransferAdaptiveStationSizingController",
                TransferParameterChangeClass.VisualOnly,
                "尺寸范围 → Slider边界与视觉缩放约束"))
            .Add(Descriptor(
                "overview.adaptive_visual_gap",
                "overview",
                "最小视觉间隙",
                FormatNumber(source.Sizing.MinimumVisualGap),
                "px",
                "TransferAdaptiveStationSizingController.MinimumVisualGap",
                TransferParameterChangeClass.VisualOnly,
                "最小间隙 → OBB冲突检测 → 实际适配尺寸"))
            .Add(Descriptor(
                "overview.adaptive_layer_tab_gap",
                "overview",
                "层级页签间隙",
                FormatNumber(source.Sizing.LayerTabGap),
                "px",
                "TransferAdaptiveStationSizingController.LayerTabGap",
                TransferParameterChangeClass.VisualOnly,
                "工位实际尺寸 → 页签锚点位置"))
            .Add(Descriptor(
                "overview.adaptive_coincident_tolerance",
                "overview",
                "同位显示层容差",
                FormatNumber(source.Sizing.CoincidentLayerTolerance),
                "px",
                "TransferAdaptiveStationSizingController.CoincidentLayerTolerance",
                TransferParameterChangeClass.VisualOnly,
                "同位容差 → S06/S10与S04/S11不互相压缩"));
    }

    private static void AddSceneAssets(
        TransferParameterCatalog catalog,
        TransferParameterCatalogSource source)
    {
        TransferParameterCategory category = catalog.AddCategory(
            "assets",
            "场景素材 / Scene Assets",
            "Chamber、EFEM、FOUP、Gate、Guide、Wafer及机械臂Sprite的变换与纹理来源。") ;

        Node background = source.SceneAssetsRoot?.GetNodeOrNull<Node>(
            "BackgroundSlices");
        if (background != null)
        {
            foreach (Sprite2D sprite in background.GetChildren().OfType<Sprite2D>())
                AddSpriteDescriptors(category, "assets", sprite, false);
        }

        if (source.Demo.Wafer != null)
            AddSpriteDescriptors(category, "assets", source.Demo.Wafer, false);

        if (source.EquipmentRoot != null)
        {
            foreach (Node node in source.EquipmentRoot.FindChildren(
                         "*", "Sprite2D", true, false))
            {
                if (node is Sprite2D sprite)
                    AddSpriteDescriptors(category, "assets", sprite, false);
            }
        }

        if (source.LayerSwitchersRoot != null)
        {
            foreach (TransferStationLayerSwitcher switcher in
                     source.LayerSwitchersRoot.GetChildren()
                         .OfType<TransferStationLayerSwitcher>())
            {
                string id = SanitizeId(SafePath(switcher));
                category
                    .Add(Descriptor(
                        $"assets.switcher.{id}.duration",
                        "assets",
                        $"{switcher.Name} 层切换时长",
                        FormatNumber(switcher.TransitionDuration),
                        "s",
                        $"{SafePath(switcher)}.TransitionDuration",
                        TransferParameterChangeClass.VisualOnly,
                        "页签选择 → 显示层缩放/透明度过渡；不改变传片路线"))
                    .Add(Descriptor(
                        $"assets.switcher.{id}.state",
                        "assets",
                        $"{switcher.Name} 当前显示层",
                        "运行时派生",
                        string.Empty,
                        SafePath(switcher),
                        TransferParameterChangeClass.DerivedReadOnly,
                        "层级页签状态 → S06/S10或S04/S11可见性",
                        runtimeValueProvider: () =>
                            switcher.IsLowerLayerSelected ? "下层" : "上层"))
                    .Add(Descriptor(
                        $"assets.switcher.{id}.inactive_scale",
                        "assets",
                        $"{switcher.Name} 非激活缩放",
                        FormatNumber(switcher.InactiveScale),
                        "ratio",
                        $"{SafePath(switcher)}.InactiveScale",
                        TransferParameterChangeClass.VisualOnly,
                        "页签切换 → 非激活层视觉缩放"))
                    .Add(Descriptor(
                        $"assets.switcher.{id}.z_offset",
                        "assets",
                        $"{switcher.Name} 激活层Z偏移",
                        switcher.ActiveZOffset.ToString(),
                        "z-index",
                        $"{SafePath(switcher)}.ActiveZOffset",
                        TransferParameterChangeClass.VisualOnly,
                        "页签切换 → 激活层显示层级"));
            }
        }
    }

    private static void AddStations(
        TransferParameterCatalog catalog,
        TransferParameterCatalogSource source)
    {
        catalog.AddCategory(
            "stations",
            "全部工位 / All Stations",
            "预期枚举、真实工位、仅显示层、路线步骤和Path端点的并集。缺失项仍保留。") ;

        Dictionary<string, TransferStationNode> physical = new(
            StringComparer.Ordinal);
        foreach (TransferStationNode station in source.Demo.StationsRoot
                     .GetChildren()
                     .OfType<TransferStationNode>())
        {
            physical[station.StationId.ToString()] = station;
        }

        Dictionary<string, Node2D> display = new(StringComparer.Ordinal);
        if (source.DisplayStationsRoot != null)
        {
            foreach (Node2D station in source.DisplayStationsRoot
                         .GetChildren()
                         .OfType<Node2D>())
            {
                display[station.Name.ToString()] = station;
            }
        }

        HashSet<string> names = new(StringComparer.Ordinal);
        foreach (TransferStationId station in Enum.GetValues<TransferStationId>())
            names.Add(station.ToString());
        foreach (string name in physical.Keys)
            names.Add(name);
        foreach (string name in display.Keys)
            names.Add(name);
        foreach (TransferRouteDefinition route in source.Demo.Routes ?? new())
        {
            if (route?.Steps == null)
                continue;
            foreach (TransferRouteStep step in route.Steps)
            {
                if (step != null)
                    names.Add(step.Station.ToString());
            }
        }
        foreach (TransferPathEdge edge in source.Demo.PathsRoot.GetChildren()
                     .OfType<TransferPathEdge>())
        {
            names.Add(edge.FromStation.ToString());
            names.Add(edge.ToStation.ToString());
        }

        List<string> orderedNames = Enum.GetValues<TransferStationId>()
            .Select(value => value.ToString())
            .Concat(names.Where(name => !Enum.TryParse(name, out TransferStationId _))
                .OrderBy(name => name, StringComparer.Ordinal))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        foreach (string name in orderedNames)
        {
            physical.TryGetValue(name, out TransferStationNode station);
            display.TryGetValue(name, out Node2D displayStation);
            AddStationCategory(catalog, source, name, station, displayStation);
        }
    }

    private static void AddStationCategory(
        TransferParameterCatalog catalog,
        TransferParameterCatalogSource source,
        string stationName,
        TransferStationNode station,
        Node2D displayStation)
    {
        bool isPhysical = station != null;
        bool isDisplayOnly = !isPhysical && displayStation != null;
        Node2D root = station ?? displayStation;
        string groupId = $"station:{stationName}";
        string kind = isPhysical
            ? "传输工位"
            : isDisplayOnly
                ? "仅显示层"
                : "缺失";
        TransferParameterCategory category = catalog.AddCategory(
            groupId,
            $"{stationName}  ·  {kind}",
            isPhysical
                ? "物理中心是运动规划和Mask放置的事实源；Visual尺寸只影响显示。"
                : isDisplayOnly
                    ? "该层仅参与页签显示，不提供传片路径。"
                    : "目录中存在引用或预期枚举，但场景没有对应节点。",
            "stations");

        string[] pathReferences = FindPathReferences(source.Demo, stationName);
        string[] routeReferences = FindRouteReferences(source.Demo, stationName);
        string[] allReferences = pathReferences.Concat(routeReferences).ToArray();
        category.Add(Descriptor(
            $"{groupId}.presence",
            groupId,
            "存在状态",
            kind,
            string.Empty,
            root == null ? "Station目录并集" : SafePath(root),
            isPhysical
                ? TransferParameterChangeClass.RequiresSceneReload
                : TransferParameterChangeClass.DerivedReadOnly,
            isPhysical
                ? "节点存在性 → 路线/Path/机械臂能力校验"
                : "目录并集 → 缺失诊断或仅显示层",
            allReferences));

        if (root == null)
            return;

        Vector2 configuredRootPosition = root.Position;
        float configuredRootRotation = root.Rotation;
        category
            .Add(Descriptor(
                $"{groupId}.root_local_position",
                groupId,
                "根节点本地位置",
                FormatVector(configuredRootPosition),
                "px",
                $"{SafePath(root)}.Position",
                isPhysical
                    ? TransferParameterChangeClass.RequiresSceneReload
                    : TransferParameterChangeClass.VisualOnly,
                isPhysical ? StationPositionImpact : "显示层位置 → 页签叠层视觉",
                allReferences,
                () => FormatVector(root.Position)))
            .Add(Descriptor(
                $"{groupId}.root_global_position",
                groupId,
                "根节点全局位置",
                "由父级变换派生",
                "px",
                $"{SafePath(root)}.GlobalPosition",
                TransferParameterChangeClass.DerivedReadOnly,
                isPhysical ? StationPositionImpact : "显示层世界坐标 → 叠层视觉",
                allReferences,
                () => FormatVector(root.GlobalPosition)))
            .Add(Descriptor(
                $"{groupId}.root_rotation",
                groupId,
                "根节点旋转",
                FormatAngle(configuredRootRotation),
                "deg",
                $"{SafePath(root)}.Rotation",
                isPhysical
                    ? TransferParameterChangeClass.RequiresSceneReload
                    : TransferParameterChangeClass.VisualOnly,
                isPhysical
                    ? "Station旋转 → Visual/Marker局部坐标 → 工位姿态"
                    : "显示层旋转 → 叠层视觉",
                allReferences,
                () => FormatAngle(root.GlobalRotation)));

        if (isPhysical)
        {
            category.Add(Descriptor(
                $"{groupId}.capability",
                groupId,
                "机械臂能力",
                station.AccessibleArms.ToString(),
                string.Empty,
                $"{SafePath(station)}.AccessibleArms",
                TransferParameterChangeClass.RequiresSceneReload,
                "工位能力 → 路线步骤执行臂校验 → 运动规划",
                allReferences));
        }

        Sprite2D visual = isPhysical
            ? station.Visual
            : root.GetNodeOrNull<Sprite2D>("Visual");
        Label label = isPhysical
            ? station.NameLabel
            : root.GetNodeOrNull<Label>("NameLabel");
        if (visual != null)
        {
            Vector2 configuredVisualPosition = visual.Position;
            float configuredVisualRotation = visual.Rotation;
            Vector2 configuredVisualScale =
                source.Sizing.GetOriginalVisualScale(stationName);
            bool placementUsesVisual = isPhysical &&
                (station.PlacementOrientation == null ||
                 station.PlacementOrientation == visual);
            category
                .Add(Descriptor(
                    $"{groupId}.texture",
                    groupId,
                    "Visual纹理来源",
                    visual.Texture?.ResourcePath ?? "未绑定",
                    string.Empty,
                    $"{SafePath(visual)}.Texture",
                    TransferParameterChangeClass.VisualOnly,
                    "纹理资源 → 工位视觉外观"))
                .Add(Descriptor(
                    $"{groupId}.texture_size",
                    groupId,
                    "纹理原始尺寸",
                    FormatVector(visual.Texture?.GetSize() ?? Vector2.Zero),
                    "px",
                    "Texture.GetSize()",
                    TransferParameterChangeClass.DerivedReadOnly,
                    "纹理尺寸 × Visual.Scale → 实际显示尺寸"))
                .Add(Descriptor(
                    $"{groupId}.requested_size",
                    groupId,
                    "请求视觉尺寸",
                    FormatNumber(source.Sizing.GetRequestedSize(stationName)),
                    "px",
                    "TransferAdaptiveStationSizingController.SizeOverrides/RequestedStationSize",
                    TransferParameterChangeClass.VisualOnly,
                    "请求尺寸 → 冲突检测 → 实际适配尺寸",
                    runtimeValueProvider: () => FormatNumber(
                        source.Sizing.GetRequestedSize(stationName))))
                .Add(Descriptor(
                    $"{groupId}.effective_size",
                    groupId,
                    "实际适配尺寸",
                    "由邻近冲突计算",
                    "px",
                    "TransferAdaptiveStationSizingController.ApplyLayout",
                    TransferParameterChangeClass.DerivedReadOnly,
                    "请求尺寸 + 邻近中心距 + 最小间隙 → Visual.Scale",
                    runtimeValueProvider: () => FormatNumber(
                        source.Sizing.GetEffectiveSize(stationName))))
                .Add(Descriptor(
                    $"{groupId}.visual_local_position",
                    groupId,
                    "Visual本地位置",
                    FormatVector(configuredVisualPosition),
                    "px",
                    $"{SafePath(visual)}.Position",
                    TransferParameterChangeClass.VisualOnly,
                    "Visual局部偏移 → 视觉中心；不改变Station物理中心",
                    runtimeValueProvider: () => FormatVector(visual.Position)))
                .Add(Descriptor(
                    $"{groupId}.visual_global_position",
                    groupId,
                    "Visual全局位置",
                    "由Station与Visual局部变换派生",
                    "px",
                    $"{SafePath(visual)}.GlobalPosition",
                    TransferParameterChangeClass.DerivedReadOnly,
                    "Station变换 + Visual偏移 → 屏幕视觉位置",
                    runtimeValueProvider: () => FormatVector(visual.GlobalPosition)))
                .Add(Descriptor(
                    $"{groupId}.visual_scale",
                    groupId,
                    "Visual缩放",
                    FormatVector(configuredVisualScale),
                    "ratio",
                    $"{SafePath(visual)}.Scale",
                    TransferParameterChangeClass.VisualOnly,
                    "请求/适配尺寸 ÷ 纹理尺寸 → Visual.Scale",
                    runtimeValueProvider: () => FormatVector(visual.Scale)))
                .Add(Descriptor(
                    $"{groupId}.visual_rotation",
                    groupId,
                    "Visual旋转",
                    FormatAngle(configuredVisualRotation),
                    "deg",
                    $"{SafePath(visual)}.Rotation",
                    placementUsesVisual
                        ? TransferParameterChangeClass.RequiresSceneReload
                        : TransferParameterChangeClass.VisualOnly,
                    placementUsesVisual
                        ? "Visual旋转兼任PlacementOrientation → Mask落片方向"
                        : "Visual旋转 → 仅工位外观",
                    runtimeValueProvider: () => FormatAngle(visual.GlobalRotation)))
                .Add(Descriptor(
                    $"{groupId}.nearest",
                    groupId,
                    "最近邻工位",
                    "由当前工位中心计算",
                    string.Empty,
                    "TransferAdaptiveStationSizingController",
                    TransferParameterChangeClass.DerivedReadOnly,
                    "中心距 → 视觉尺寸冲突策略",
                    runtimeValueProvider: () =>
                        source.Sizing.GetNearestStationSummary(stationName)))
                .Add(Descriptor(
                    $"{groupId}.conflict",
                    groupId,
                    "视觉冲突状态",
                    "由OBB与最小间隙计算",
                    string.Empty,
                    "TransferAdaptiveStationSizing.OverlapsWithGap",
                    TransferParameterChangeClass.DerivedReadOnly,
                    "实际适配尺寸 + 旋转 + 中心距 → 冲突状态",
                    runtimeValueProvider: () =>
                        source.Sizing.GetVisualConflictSummary(stationName)));
        }

        if (label != null)
        {
            category
                .Add(Descriptor(
                    $"{groupId}.label_bounds",
                    groupId,
                    "Label位置与尺寸",
                    $"pos={FormatVector(source.Sizing.GetOriginalLabelPosition(stationName))}, " +
                    $"size={FormatVector(source.Sizing.GetOriginalLabelSize(stationName))}",
                    "px",
                    SafePath(label),
                    TransferParameterChangeClass.VisualOnly,
                    "Label区域 → 工位名称可读性",
                    runtimeValueProvider: () =>
                        $"pos={FormatVector(label.Position)}, size={FormatVector(label.Size)}"))
                .Add(Descriptor(
                    $"{groupId}.label_rotation",
                    groupId,
                    "Label旋转",
                    FormatAngle(source.Sizing.GetOriginalLabelRotation(stationName)),
                    "deg",
                    $"{SafePath(label)}.Rotation",
                    TransferParameterChangeClass.VisualOnly,
                    "Label旋转 → 工位名称朝向",
                    runtimeValueProvider: () => FormatAngle(
                        label.GetGlobalTransform().Rotation)));
        }

        if (!isPhysical)
            return;

        category.Add(Descriptor(
            $"{groupId}.placement_rotation",
            groupId,
            "Mask放置方向",
            FormatAngle(station.PlacementGlobalRotation),
            "deg",
            station.PlacementOrientation == null
                ? SafePath(station)
                : SafePath(station.PlacementOrientation),
            TransferParameterChangeClass.RequiresSceneReload,
            "PlacementOrientation → PlaceDwell时Mask.GlobalRotation",
            allReferences,
            () => FormatAngle(station.PlacementGlobalRotation)));
        AddMarkerDescriptor(
            category,
            groupId,
            "arm1_base_anchor",
            "Arm1 Base Anchor",
            station.Arm1BaseAnchor,
            "Anchor → Dock A/B解析 → Arm1基座轴位置",
            allReferences);
        AddMarkerDescriptor(
            category,
            groupId,
            "arm1_home_tcp",
            "Arm1 Home TCP",
            station.Arm1HomeTcp,
            "Home TCP → StationMotionPlanner起点/终点 → Action Zero",
            allReferences);
        AddMarkerDescriptor(
            category,
            groupId,
            "arm1_inline_start",
            "Arm1 Inline Start",
            station.Arm1InlineStart,
            "Inline Start → Radial/Transition/Inline路径分段",
            allReferences);
        category
            .Add(Descriptor(
                $"{groupId}.paths",
                groupId,
                "关联Path2D",
                pathReferences.Length == 0 ? "无" : string.Join("，", pathReferences),
                string.Empty,
                SafePath(source.Demo.PathsRoot),
                TransferParameterChangeClass.DerivedReadOnly,
                "Path引用 → 相邻腿可执行性",
                pathReferences))
            .Add(Descriptor(
                $"{groupId}.routes",
                groupId,
                "关联路线与步骤",
                routeReferences.Length == 0 ? "无" : string.Join("；", routeReferences),
                string.Empty,
                $"{SafePath(source.Demo)}.Routes",
                TransferParameterChangeClass.DerivedReadOnly,
                "RouteStep引用 → 工位发生顺序与ArrivalArm",
                routeReferences));
    }

    private static void AddArm(
        TransferParameterCatalog catalog,
        TransferParameterCatalogSource source,
        TransferArmId arm)
    {
        TransferMaskDemoController demo = source.Demo;
        bool arm1 = arm == TransferArmId.Arm1;
        string groupId = arm1 ? "arm1" : "arm2";
        Node2D baseMover = arm1 ? demo.Arm1BaseMover : null;
        Node2D baseOrigin = arm1 ? demo.Arm1BaseOrigin : demo.Arm2BaseOrigin;
        Node2D joint2 = arm1 ? demo.Arm1Joint2 : demo.Arm2Joint2;
        Node2D joint3 = arm1 ? demo.Arm1Joint3 : demo.Arm2Joint3;
        Node2D joint4 = arm1 ? demo.Arm1Joint4 : demo.Arm2Joint4;
        Node2D endEffector = arm1 ? demo.Arm1EndEffector : demo.Arm2EndEffector;
        TransferParameterCategory category = catalog.AddCategory(
            groupId,
            arm1 ? "Arm1 移动基座机械臂" : "Arm2 腔室机械臂",
            arm1
                ? "A—B移动基座、关节、TCP和Action Zero。"
                : "固定基座、径向取放、允许运动包络和Action Zero。") ;

        AddNodeTransformDescriptors(category, groupId, "BaseMover", baseMover,
            arm1 ? "BaseMover → A—B轴位置 → Arm1局部IK基座" : "未配置");
        AddNodeTransformDescriptors(category, groupId, "BaseOrigin", baseOrigin,
            "BaseOrigin → 平面运动学基座坐标系");
        AddJointDescriptor(category, groupId, "Joint2", joint2,
            "Joint2 → 机械臂整体回转");
        AddJointDescriptor(category, groupId, "Joint3", joint3,
            "Joint3 → BendSign与折弯程度");
        AddJointDescriptor(category, groupId, "Joint4", joint4,
            "Joint4 → ToolDirection补偿");
        AddNodeTransformDescriptors(category, groupId, "EndEffector", endEffector,
            "EndEffector + PickupLocalOffset → 实时Pickup TCP");

        category
            .Add(Descriptor(
                $"{groupId}.pickup_tcp",
                groupId,
                "Pickup TCP",
                "由末端与Pickup Offset派生",
                "px",
                "EndEffector.GlobalTransform + PickupLocalOffset",
                TransferParameterChangeClass.DerivedReadOnly,
                "Pickup TCP → Mask跟随点 / 工位到达残差",
                runtimeValueProvider: () => FormatVector(
                    ComputePickupTcp(endEffector, demo.PickupLocalOffset))))
            .Add(Descriptor(
                $"{groupId}.tool_angle",
                groupId,
                "Tool Angle",
                "J2 + J3 + J4",
                "deg",
                "Joint2/Joint3/Joint4.Rotation",
                TransferParameterChangeClass.DerivedReadOnly,
                "Tool Angle → 片叉方向与Mask跟随旋转",
                runtimeValueProvider: () => FormatAngle(
                    (joint2?.GlobalRotation ?? 0f) +
                    (joint3?.Rotation ?? 0f) +
                    (joint4?.Rotation ?? 0f))))
            .Add(Descriptor(
                $"{groupId}.link1",
                groupId,
                "Link1 Length",
                FormatNumber(demo.ActionZeroProfile?.Link1Length ?? float.NaN),
                "px",
                "TransferActionZeroProfile.Link1Length",
                TransferParameterChangeClass.RequiresSceneReload,
                "Link1 → 可达环/IK/Action Zero/所有关节轨迹"))
            .Add(Descriptor(
                $"{groupId}.link2",
                groupId,
                "Link2 Length",
                FormatNumber(demo.ActionZeroProfile?.Link2Length ?? float.NaN),
                "px",
                "TransferActionZeroProfile.Link2Length",
                TransferParameterChangeClass.RequiresSceneReload,
                "Link2 → 可达环/IK/Action Zero/所有关节轨迹"))
            .Add(Descriptor(
                $"{groupId}.tool_offset",
                groupId,
                "Tool Local Offset",
                FormatVector(demo.ActionZeroProfile?.ToolLocalOffset ?? Vector2.Zero),
                "px",
                "TransferActionZeroProfile.ToolLocalOffset",
                TransferParameterChangeClass.RequiresSceneReload,
                "工具偏移 → 腕点/TCP/Action Zero/路径可达性"))
            .Add(Descriptor(
                $"{groupId}.pickup_offset",
                groupId,
                "Pickup Local Offset",
                FormatVector(demo.PickupLocalOffset),
                "px",
                $"{SafePath(demo)}.PickupLocalOffset",
                TransferParameterChangeClass.RequiresSceneReload,
                "Pickup Offset → Mask跟随点与TCP残差"))
            .Add(Descriptor(
                $"{groupId}.bend_sign",
                groupId,
                "BendSign",
                (arm1 ? demo.Arm1ActionZeroBendSign : demo.Arm2ActionZeroBendSign)
                    .ToString(),
                string.Empty,
                "TransferActionZeroProfile/ResolvedSolution",
                TransferParameterChangeClass.RequiresSceneReload,
                "BendSign → 肘部IK分支"))
            .Add(Descriptor(
                $"{groupId}.target_bend",
                groupId,
                "TargetBend",
                FormatNumber(arm1
                    ? demo.Arm1ActionZeroTargetBendDegrees
                    : demo.Arm2ActionZeroTargetBendDegrees),
                "deg",
                "TransferActionZeroProfile/ResolvedSolution",
                TransferParameterChangeClass.RequiresSceneReload,
                "TargetBend → Action Zero腕点距离与关节姿态"))
            .Add(Descriptor(
                $"{groupId}.wrist_side",
                groupId,
                "WristSide",
                (arm1
                    ? demo.Arm1ActionZeroExpectedWristSide
                    : demo.Arm2ActionZeroExpectedWristSide).ToString(),
                string.Empty,
                "TransferActionZeroProfile/ResolvedSolution",
                TransferParameterChangeClass.RequiresSceneReload,
                "WristSide → 腕点拓扑与Action Zero TCP半径"))
            .Add(Descriptor(
                $"{groupId}.wrist_distance",
                groupId,
                "Action Zero有符号腕点距离",
                FormatNumber(arm1
                    ? demo.Arm1ActionZeroSignedWristDistance
                    : demo.Arm2ActionZeroSignedWristDistance),
                "px",
                "TransferActionZeroSolution.SignedWristDistance",
                TransferParameterChangeClass.DerivedReadOnly,
                "Bend + WristSide → 腕点拓扑",
                runtimeValueProvider: () => FormatWristSnapshot(
                    arm1
                        ? source.Runtime?.LatestSnapshot?.Arm1WristSide
                        : source.Runtime?.LatestSnapshot?.Arm2WristSide)));

        if (arm1)
        {
            AddMarkerDescriptor(category, groupId, "dock_a", "Dock A", demo.Arm1DockA,
                "Dock A/B → Arm1移动轴与合法基座范围");
            AddMarkerDescriptor(category, groupId, "dock_b", "Dock B", demo.Arm1DockB,
                "Dock A/B → Arm1移动轴与合法基座范围");
            AddMarkerDescriptor(category, groupId, "park_tcp_a", "Park TCP A", demo.Arm1ParkTcpA,
                "Park Marker → 长期无动作全局Park");
            AddMarkerDescriptor(category, groupId, "park_tcp_b", "Park TCP B", demo.Arm1ParkTcpB,
                "Park Marker → 长期无动作全局Park");
            category.Add(Descriptor(
                $"{groupId}.base_axis_tolerance",
                groupId,
                "基座轴容差",
                FormatNumber(demo.Arm1BaseAxisTolerance),
                "px",
                $"{SafePath(demo)}.Arm1BaseAxisTolerance",
                TransferParameterChangeClass.RequiresSceneReload,
                "轴容差 → Dock解析与越界阻断"));
        }
        else
        {
            AddMarkerDescriptor(category, groupId, "action_zero_tcp", "Action Zero TCP",
                demo.Arm2ActionZeroTcp,
                "Action Zero Marker → Profile一致性校验");
            category
                .Add(Descriptor(
                    $"{groupId}.polar_interlock",
                    groupId,
                    "径向/回转互锁容差",
                    FormatNumber(demo.Arm2PolarInterlockTolerance),
                    "deg",
                    $"{SafePath(demo)}.Arm2PolarInterlockTolerance",
                    TransferParameterChangeClass.RequiresSceneReload,
                    "互锁容差 → 禁止Joint2回转与径向伸缩同帧发生"))
                .Add(Descriptor(
                    $"{groupId}.allowed_area",
                    groupId,
                    "允许运动包络",
                    demo.Arm2AllowedMotionArea == null
                        ? "未绑定"
                        : $"{demo.Arm2AllowedMotionArea.Polygon.Length} 顶点",
                    "polygon",
                    SafePath(demo.Arm2AllowedMotionArea),
                    TransferParameterChangeClass.RequiresSceneReload,
                    "Polygon2D → Arm2连杆中心线包络预检"));
        }
    }

    private static void AddCalibration(
        TransferParameterCatalog catalog,
        TransferParameterCatalogSource source)
    {
        TransferParameterCategory category = catalog.AddCategory(
            "calibration",
            "校准 / Calibration",
            "Dock、Park、Action Zero、工位Marker与设备中轴校准。") ;
        TransferMaskDemoController demo = source.Demo;
        AddMarkerDescriptor(category, "calibration", "dock_a", "Arm1 Dock A", demo.Arm1DockA,
            "Dock A/B → Arm1基座轴");
        AddMarkerDescriptor(category, "calibration", "dock_b", "Arm1 Dock B", demo.Arm1DockB,
            "Dock A/B → Arm1基座轴");
        AddMarkerDescriptor(category, "calibration", "park_tcp_a", "Arm1 Park TCP A", demo.Arm1ParkTcpA,
            "Park TCP/Direction → 全局Park Pose");
        AddMarkerDescriptor(category, "calibration", "park_dir_a", "Arm1 Park Direction A", demo.Arm1ParkDirectionA,
            "Park TCP/Direction → 全局Park Pose");
        AddMarkerDescriptor(category, "calibration", "park_tcp_b", "Arm1 Park TCP B", demo.Arm1ParkTcpB,
            "Park TCP/Direction → 全局Park Pose");
        AddMarkerDescriptor(category, "calibration", "park_dir_b", "Arm1 Park Direction B", demo.Arm1ParkDirectionB,
            "Park TCP/Direction → 全局Park Pose");
        AddMarkerDescriptor(category, "calibration", "action_tcp", "Arm1 Action Zero TCP Reference", demo.Arm1ActionZeroTcpReference,
            "Action Zero Marker → Profile一致性校验");
        AddMarkerDescriptor(category, "calibration", "action_dir", "Arm1 Action Zero Direction", demo.Arm1ActionZeroDirectionReference,
            "Action Zero方向 → ToolDirection一致性校验");
        AddMarkerDescriptor(category, "calibration", "arm2_action_tcp", "Arm2 Action Zero TCP", demo.Arm2ActionZeroTcp,
            "Action Zero Marker → Profile一致性校验");
        category.Add(Descriptor(
            "calibration.centerline_tolerance",
            "calibration",
            "设备中轴对齐容差",
            FormatNumber(demo.CenterlineAlignmentTolerance),
            "px",
            $"{SafePath(demo)}.CenterlineAlignmentTolerance",
            TransferParameterChangeClass.RequiresSceneReload,
            "F01/S03/S07/DockA/双臂基座 → 中轴启动校验"));
    }

    private static void AddPaths(
        TransferParameterCatalog catalog,
        TransferParameterCatalogSource source)
    {
        TransferParameterCategory category = catalog.AddCategory(
            "paths",
            "路径 / Paths",
            "八条Path2D的配置、烘焙长度、端点残差和路线引用。") ;
        Dictionary<TransferStationId, TransferStationNode> stations =
            source.Demo.StationsRoot.GetChildren()
                .OfType<TransferStationNode>()
                .ToDictionary(station => station.StationId);
        foreach (TransferPathEdge edge in source.Demo.PathsRoot.GetChildren()
                     .OfType<TransferPathEdge>())
        {
            string id = $"paths.{edge.Name}";
            Vector2 configuredStart = edge.SampleGlobal(0f, false);
            Vector2 configuredEnd = edge.SampleGlobal(1f, false);
            string[] routeRefs = FindRoutesUsingLeg(source.Demo, edge);
            category
                .Add(Descriptor(
                    $"{id}.definition",
                    "paths",
                    edge.Name.ToString(),
                    $"{edge.FromStation} → {edge.ToStation}; " +
                    $"arm={edge.ExecutingArm}; bidirectional={edge.Bidirectional}",
                    string.Empty,
                    SafePath(edge),
                    TransferParameterChangeClass.RequiresSceneReload,
                    "Path定义 → 路线腿匹配与执行臂",
                    routeRefs))
                .Add(Descriptor(
                    $"{id}.endpoints",
                    "paths",
                    $"{edge.Name} 首尾点",
                    $"{FormatVector(configuredStart)} → {FormatVector(configuredEnd)}",
                    "px",
                    $"{SafePath(edge)}.Curve",
                    TransferParameterChangeClass.RequiresSceneReload,
                    "Curve端点 → Station中心一致性校验",
                    routeRefs,
                    () => $"{FormatVector(edge.SampleGlobal(0f, false))} → " +
                          FormatVector(edge.SampleGlobal(1f, false))))
                .Add(Descriptor(
                    $"{id}.length",
                    "paths",
                    $"{edge.Name} 烘焙长度",
                    "Curve2D派生",
                    "px",
                    $"{SafePath(edge)}.BakedLength",
                    TransferParameterChangeClass.DerivedReadOnly,
                    "Curve几何 → 路径采样与进度",
                    routeRefs,
                    () => FormatNumber(edge.BakedLength)))
                .Add(Descriptor(
                    $"{id}.residual",
                    "paths",
                    $"{edge.Name} 端点残差",
                    "Station中心与Curve端点距离",
                    "px",
                    "TransferPathEdge.SampleGlobal + Station.GlobalPosition",
                    TransferParameterChangeClass.DerivedReadOnly,
                    "端点残差 → 配置有效性",
                    routeRefs,
                    () => FormatEndpointResidual(edge, stations)));
        }
    }

    private static void AddRoutes(
        TransferParameterCatalog catalog,
        TransferParameterCatalogSource source)
    {
        TransferParameterCategory category = catalog.AddCategory(
            "routes",
            "路线 / Routes",
            "路线步骤、ArrivalArm、Turnaround与当前步骤。") ;
        for (int routeIndex = 0; routeIndex < source.Demo.Routes.Count; routeIndex++)
        {
            int capturedIndex = routeIndex;
            TransferRouteDefinition route = source.Demo.Routes[routeIndex];
            if (route == null)
                continue;
            string steps = route.Steps == null
                ? "无步骤"
                : string.Join(
                    " → ",
                    route.Steps.Select((step, index) => step == null
                        ? $"{index}:null"
                        : $"{index}:{step.Station}[{step.ArrivalArm}, {step.PhaseMarker}]"));
            category
                .Add(Descriptor(
                    $"routes.{routeIndex}.definition",
                    "routes",
                    $"路线 {routeIndex + 1}：{route.DisplayName}",
                    $"kind={route.RouteKind}; steps={route.Steps?.Count ?? 0}",
                    string.Empty,
                    route.ResourcePath,
                    TransferParameterChangeClass.RequiresSceneReload,
                    "RouteDefinition → 工位顺序、阶段边界与执行臂",
                    route.Steps?.Where(step => step != null)
                        .Select(step => step.Station.ToString())))
                .Add(Descriptor(
                    $"routes.{routeIndex}.steps",
                    "routes",
                    $"{route.DisplayName} 完整步骤",
                    steps,
                    string.Empty,
                    $"{route.ResourcePath}.Steps",
                    TransferParameterChangeClass.RequiresSceneReload,
                    "RouteStep索引 → 进度Occurrence与动画腿",
                    runtimeValueProvider: () =>
                        source.Demo.SelectedRouteIndex == capturedIndex
                            ? $"当前路线；sourceStep={source.Runtime?.LatestSnapshot?.CurrentSourceStepIndex ?? -1}"
                            : "非当前路线"));
        }
    }

    private static void AddTimingAndConstraints(
        TransferParameterCatalog catalog,
        TransferParameterCatalogSource source)
    {
        TransferMaskDemoController demo = source.Demo;
        TransferParameterCategory category = catalog.AddCategory(
            "timing",
            "时序与约束 / Timing & Constraints",
            "Station Planner、速度、Ramp、停留、循环、采样和容差参数。") ;
        AddScalar(category, "station_speed", "末端巡航速度", demo.StationEndEffectorSpeedPxPerSecond,
            "px/s", "StationEndEffectorSpeedPxPerSecond", TransferParameterChangeClass.RequiresIdleRebuild,
            "速度 → ArcLengthMotionProfile → 局部动作时长");
        AddScalar(category, "station_ramp", "运动Ramp", demo.StationMotionRampDuration,
            "s", "StationMotionRampDuration", TransferParameterChangeClass.RequiresIdleRebuild,
            "Ramp → 加减速区与段持续时间");
        AddScalar(category, "arm1_centerline", "Arm1中心线容差", demo.Arm1CenterLineTolerance,
            "px", "Arm1CenterLineTolerance", TransferParameterChangeClass.RequiresSceneReload,
            "中心线容差 → 工位动作类型与轴向对齐判断");
        AddScalar(category, "radial_clearance", "Arm1 Radial Clearance", demo.Arm1RadialClearance,
            "px", "Arm1RadialClearance", TransferParameterChangeClass.RequiresSceneReload,
            "Radial Clearance → Radial/Transition分界");
        AddScalar(category, "transition_trim", "Arm1 Transition Trim", demo.Arm1TransitionTrimDistance,
            "px", "Arm1TransitionTrimDistance", TransferParameterChangeClass.RequiresSceneReload,
            "Trim → Transition/Inline几何");
        AddScalar(category, "bezier_ratio", "Arm1 Bezier Handle Ratio", demo.Arm1BezierHandleRatio,
            "ratio", "Arm1BezierHandleRatio", TransferParameterChangeClass.RequiresSceneReload,
            "Handle Ratio → Transition曲率");
        AddScalar(category, "wrist_margin", "Arm1 Wrist Singularity Margin", demo.Arm1WristSingularityMargin,
            "px", "Arm1WristSingularityMargin", TransferParameterChangeClass.RequiresSceneReload,
            "奇异余量 → Station路径可构建性");
        AddScalar(category, "max_radial_joint", "Arm1最大径向关节行程", demo.Arm1MaxRadialJointTravelDegrees,
            "deg", "Arm1MaxRadialJointTravelDegrees", TransferParameterChangeClass.RequiresSceneReload,
            "最大行程 → 径向规划阻断阈值");
        AddScalar(category, "curve_approach", "Curve Approach Fraction", demo.CurveApproachFraction,
            "ratio", "CurveApproachFraction", TransferParameterChangeClass.RequiresSceneReload,
            "Approach Fraction → 路径分段采样");
        AddScalar(category, "tangent_distance", "Tangent Sample Distance", demo.TangentSampleDistance,
            "px", "TangentSampleDistance", TransferParameterChangeClass.RequiresSceneReload,
            "切线采样 → 进出站方向校验");
        AddScalar(category, "endpoint_tolerance", "Path端点容差", demo.PathEndpointTolerance,
            "px", "PathEndpointTolerance", TransferParameterChangeClass.RequiresSceneReload,
            "端点容差 → Curve/Station一致性");
        AddScalar(category, "residual_tolerance", "Path残差容差", demo.PathResidualTolerance,
            "px", "PathResidualTolerance", TransferParameterChangeClass.RequiresSceneReload,
            "残差容差 → IK/路径验证");
        AddScalar(category, "validation_samples", "Path验证采样数", demo.PathValidationSamples,
            "samples", "PathValidationSamples", TransferParameterChangeClass.RequiresSceneReload,
            "采样数 → 离线可达性与连续性验证密度");
        AddScalar(category, "radial_tangent", "Arm2径向切线容差", demo.Arm2RadialTangentToleranceDegrees,
            "deg", "Arm2RadialTangentToleranceDegrees", TransferParameterChangeClass.RequiresSceneReload,
            "切线容差 → Arm2首末径向校验");
        AddScalar(category, "joint_step", "关节步长上限", demo.ValidationJointStepLimitDegrees,
            "deg", "ValidationJointStepLimitDegrees", TransferParameterChangeClass.RequiresSceneReload,
            "步长上限 → IK分支跳变阻断");
        AddScalar(category, "action_zero_bend_tolerance", "Action Zero折弯容差", demo.ActionZeroBendToleranceDegrees,
            "deg", "ActionZeroBendToleranceDegrees", TransferParameterChangeClass.RequiresSceneReload,
            "折弯容差 → Profile/Marker一致性校验");
        AddScalar(category, "action_zero_joint_tolerance", "Arm1 Action Zero关节容差", demo.Arm1ActionZeroJointToleranceDegrees,
            "deg", "Arm1ActionZeroJointToleranceDegrees", TransferParameterChangeClass.RequiresSceneReload,
            "关节容差 → 动作零位匹配与HomeTransfer校验");
        AddScalar(category, "park_direction_tolerance", "Arm1 Park方向容差", demo.Arm1ParkDirectionToleranceDegrees,
            "deg", "Arm1ParkDirectionToleranceDegrees", TransferParameterChangeClass.RequiresSceneReload,
            "方向容差 → Park Marker校验");
        AddScalar(category, "arm2_interlock", "Arm2径向/回转互锁容差", demo.Arm2PolarInterlockTolerance,
            "deg", "Arm2PolarInterlockTolerance", TransferParameterChangeClass.RequiresSceneReload,
            "互锁容差 → 禁止径向与Joint2回转并发");
        AddScalar(category, "profile_reach_epsilon", "Profile可达误差", demo.ActionZeroProfile?.ReachEpsilon ?? float.NaN,
            "px", "ActionZeroProfile.ReachEpsilon", TransferParameterChangeClass.RequiresSceneReload,
            "ReachEpsilon → Exact IK可达环判定");
        AddScalar(category, "profile_singularity_margin", "Profile腕点奇异余量", demo.ActionZeroProfile?.WristSingularityMargin ?? float.NaN,
            "px", "ActionZeroProfile.WristSingularityMargin", TransferParameterChangeClass.RequiresSceneReload,
            "奇异余量 → Action Zero解析与拓扑保护");
        AddScalar(category, "legacy_motion_speed", "通用关节速度（兼容字段）", demo.MotionSpeedDegPerSecond,
            "deg/s", "MotionSpeedDegPerSecond", TransferParameterChangeClass.RequiresIdleRebuild,
            "兼容时序字段；是否进入当前段由执行阶段实现决定");
        AddScalar(category, "legacy_reference_speed", "参考关节速度（兼容字段）", demo.ReferenceMotionSpeedDegPerSecond,
            "deg/s", "ReferenceMotionSpeedDegPerSecond", TransferParameterChangeClass.RequiresIdleRebuild,
            "兼容时序字段；用于保持旧参数语义可追踪");
        AddScalar(category, "extend_pick", "Extend To Pick（兼容字段）", demo.ExtendToPickDuration,
            "s", "ExtendToPickDuration", TransferParameterChangeClass.RequiresIdleRebuild,
            "兼容阶段时长；当前弧长Profile可能覆盖其时长职责");
        AddScalar(category, "pick_dwell", "Pick Dwell", demo.PickDwellDuration,
            "s", "PickDwellDuration", TransferParameterChangeClass.RequiresIdleRebuild,
            "取片停留 → 状态机阶段时长");
        AddScalar(category, "retract_pick", "Retract From Pick（兼容字段）", demo.RetractFromPickDuration,
            "s", "RetractFromPickDuration", TransferParameterChangeClass.RequiresIdleRebuild,
            "兼容阶段时长；当前弧长Profile可能覆盖其时长职责");
        AddScalar(category, "home_transfer", "Home Transfer（兼容字段）", demo.HomeTransferDuration,
            "s", "HomeTransferDuration", TransferParameterChangeClass.RequiresIdleRebuild,
            "兼容阶段时长；具体执行由Arm1/Arm2 HomeTransfer规划决定");
        AddScalar(category, "extend_place", "Extend To Place（兼容字段）", demo.ExtendToPlaceDuration,
            "s", "ExtendToPlaceDuration", TransferParameterChangeClass.RequiresIdleRebuild,
            "兼容阶段时长；当前弧长Profile可能覆盖其时长职责");
        AddScalar(category, "place_dwell", "Place Dwell", demo.PlaceDwellDuration,
            "s", "PlaceDwellDuration", TransferParameterChangeClass.RequiresIdleRebuild,
            "放片停留 → Mask归属切换与完成状态");
        AddScalar(category, "retract_place", "Retract From Place（兼容字段）", demo.RetractFromPlaceDuration,
            "s", "RetractFromPlaceDuration", TransferParameterChangeClass.RequiresIdleRebuild,
            "兼容阶段时长；当前弧长Profile可能覆盖其时长职责");
        AddScalar(category, "loop_delay", "Auto Loop Delay", demo.AutoLoopDelay,
            "s", "AutoLoopDelay", TransferParameterChangeClass.RequiresIdleRebuild,
            "循环延迟 → 下一轮进度重建时机");
        AddScalar(category, "idle_park", "Arm1长期Park延迟", demo.Arm1GlobalDefaultIdleDelay,
            "s", "Arm1GlobalDefaultIdleDelay", TransferParameterChangeClass.RequiresIdleRebuild,
            "无动作时间 → 全局Park返回");
    }

    private static void AddRuntime(
        TransferParameterCatalog catalog,
        TransferParameterCatalogSource source)
    {
        TransferMaskDemoController demo = source.Demo;
        TransferParameterCategory category = catalog.AddCategory(
            "runtime",
            "实时状态 / Runtime",
            "只读状态：当前路线、步骤、机械臂、阶段、进度、晶圆归属、关节、TCP与腕点。") ;
        AddRuntime(category, "route", "当前路线", source,
            snapshot => snapshot.Route?.DisplayName ?? "—");
        AddRuntime(category, "step", "当前源步骤索引", source,
            snapshot => snapshot.CurrentSourceStepIndex.ToString());
        AddRuntime(category, "phase", "执行阶段", source,
            snapshot => snapshot.ExecutionPhase.ToString());
        AddRuntime(category, "path_phase", "路径阶段", source,
            snapshot => snapshot.PathPhase.ToString());
        AddRuntime(category, "active_arm", "当前执行臂", source,
            snapshot => snapshot.ActiveArm.ToString());
        AddRuntime(category, "source_station", "当前源工位", source,
            snapshot => ReadRouteStation(snapshot, snapshot.CurrentSourceStepIndex));
        AddRuntime(category, "target_station", "当前目标工位", source,
            snapshot => ReadRouteStation(snapshot, snapshot.CurrentSourceStepIndex + 1));
        AddRuntime(category, "progress", "到达进度", source,
            snapshot => $"{snapshot.ArrivalProgress * 100f:F1}%");
        AddRuntime(category, "running", "运行/暂停", source,
            FormatRunState);
        category
            .Add(Descriptor(
                "runtime.wafer_carrier",
                "runtime",
                "Mask携带者",
                "状态机派生",
                string.Empty,
                "TransferMaskDemoController.WaferCarrier",
                TransferParameterChangeClass.DerivedReadOnly,
                "Pick/Place阶段 → Mask唯一归属",
                runtimeValueProvider: () => demo.WaferCarrier.ToString()))
            .Add(Descriptor(
                "runtime.wafer_station",
                "runtime",
                "Mask所在工位",
                "状态机派生",
                string.Empty,
                "TransferMaskDemoController.WaferStation",
                TransferParameterChangeClass.DerivedReadOnly,
                "PlaceDwell → Mask工位归属",
                runtimeValueProvider: () => demo.WaferStation.ToString()))
            .Add(Descriptor(
                "runtime.wafer_pose",
                "runtime",
                "Mask位置/旋转",
                "场景实时值",
                "px / deg",
                SafePath(demo.Wafer),
                TransferParameterChangeClass.DerivedReadOnly,
                "Mask归属 → 工位PlacementOrientation或片叉方向",
                runtimeValueProvider: () => demo.Wafer == null
                    ? "未绑定"
                    : $"pos={FormatVector(demo.Wafer.GlobalPosition)}, " +
                      $"rot={FormatAngle(demo.Wafer.GlobalRotation)}"))
            .Add(Descriptor(
                "runtime.diagnostic",
                "runtime",
                "控制器诊断",
                "状态机派生",
                string.Empty,
                "TransferProgressSnapshot.Diagnostic",
                TransferParameterChangeClass.DerivedReadOnly,
                "配置/运动错误 → 安全停止与诊断",
                runtimeValueProvider: () =>
                    string.IsNullOrWhiteSpace(source.Runtime?.LatestSnapshot?.Diagnostic)
                        ? "无诊断"
                        : source.Runtime.LatestSnapshot.Diagnostic));
    }

    private static void AddRuntime(
        TransferParameterCategory category,
        string id,
        string name,
        TransferParameterCatalogSource source,
        Func<TransferProgressSnapshot, string> provider)
    {
        category.Add(Descriptor(
            $"runtime.{id}",
            "runtime",
            name,
            "状态机派生",
            string.Empty,
            "TransferProgressSnapshot",
            TransferParameterChangeClass.DerivedReadOnly,
            "Controller状态 → 参数看板实时值",
            runtimeValueProvider: () => source.Runtime?.LatestSnapshot == null
                ? "等待首个快照"
                : provider(source.Runtime.LatestSnapshot)));
    }

    private static void AddScalar(
        TransferParameterCategory category,
        string id,
        string name,
        float value,
        string unit,
        string sourceName,
        TransferParameterChangeClass changeClass,
        string impact)
    {
        category.Add(Descriptor(
            $"timing.{id}",
            "timing",
            name,
            FormatNumber(value),
            unit,
            $"TransferMaskDemoController.{sourceName}",
            changeClass,
            impact));
    }

    private static void AddScalar(
        TransferParameterCategory category,
        string id,
        string name,
        int value,
        string unit,
        string sourceName,
        TransferParameterChangeClass changeClass,
        string impact)
    {
        category.Add(Descriptor(
            $"timing.{id}",
            "timing",
            name,
            value.ToString(),
            unit,
            $"TransferMaskDemoController.{sourceName}",
            changeClass,
            impact));
    }

    private static void AddSpriteDescriptors(
        TransferParameterCategory category,
        string groupId,
        Sprite2D sprite,
        bool affectsPlacement)
    {
        if (sprite == null)
            return;
        string id = $"{groupId}.sprite.{SanitizeId(SafePath(sprite))}";
        category
            .Add(Descriptor(
                $"{id}.texture",
                groupId,
                $"{sprite.Name} 纹理",
                sprite.Texture?.ResourcePath ?? "未绑定",
                string.Empty,
                $"{SafePath(sprite)}.Texture",
                TransferParameterChangeClass.VisualOnly,
                "Texture → 场景素材外观"))
            .Add(Descriptor(
                $"{id}.transform",
                groupId,
                $"{sprite.Name} 变换",
                $"pos={FormatVector(sprite.Position)}, " +
                $"rot={FormatAngle(sprite.Rotation)}, scale={FormatVector(sprite.Scale)}",
                "px / deg / ratio",
                SafePath(sprite),
                affectsPlacement
                    ? TransferParameterChangeClass.RequiresSceneReload
                    : TransferParameterChangeClass.VisualOnly,
                affectsPlacement
                    ? "Sprite变换 → Mask放置方向"
                    : "Sprite变换 → 场景视觉合成",
                runtimeValueProvider: () =>
                    $"global={FormatVector(sprite.GlobalPosition)}, " +
                    $"rot={FormatAngle(sprite.GlobalRotation)}"))
            .Add(Descriptor(
                $"{id}.texture_size",
                groupId,
                $"{sprite.Name} 纹理尺寸",
                FormatVector(sprite.Texture?.GetSize() ?? Vector2.Zero),
                "px",
                "Texture.GetSize()",
                TransferParameterChangeClass.DerivedReadOnly,
                "纹理尺寸 × Scale → 显示包络"));
    }

    private static void AddNodeTransformDescriptors(
        TransferParameterCategory category,
        string groupId,
        string name,
        Node2D node,
        string impact)
    {
        if (node == null)
            return;
        Vector2 configuredPosition = node.Position;
        float configuredRotation = node.Rotation;
        category
            .Add(Descriptor(
                $"{groupId}.{name}.position",
                groupId,
                $"{name} Position",
                FormatVector(configuredPosition),
                "px",
                $"{SafePath(node)}.Position",
                TransferParameterChangeClass.RequiresSceneReload,
                impact,
                runtimeValueProvider: () => FormatVector(node.GlobalPosition)))
            .Add(Descriptor(
                $"{groupId}.{name}.rotation",
                groupId,
                $"{name} Rotation",
                FormatAngle(configuredRotation),
                "deg",
                $"{SafePath(node)}.Rotation",
                TransferParameterChangeClass.RequiresSceneReload,
                impact,
                runtimeValueProvider: () => FormatAngle(node.GlobalRotation)));
    }

    private static void AddJointDescriptor(
        TransferParameterCategory category,
        string groupId,
        string name,
        Node2D node,
        string impact)
    {
        if (node == null)
            return;
        category.Add(Descriptor(
            $"{groupId}.{name}.angle",
            groupId,
            $"{name} Angle",
            FormatAngle(node.Rotation),
            "deg",
            $"{SafePath(node)}.Rotation",
            TransferParameterChangeClass.DerivedReadOnly,
            impact,
            runtimeValueProvider: () => FormatAngle(node.Rotation)));
    }

    private static void AddMarkerDescriptor(
        TransferParameterCategory category,
        string groupId,
        string id,
        string name,
        Marker2D marker,
        string impact,
        IEnumerable<string> references = null)
    {
        if (marker == null)
        {
            category.Add(Descriptor(
                $"{groupId}.{id}",
                groupId,
                name,
                "未绑定",
                string.Empty,
                "Scene Marker binding",
                TransferParameterChangeClass.DerivedReadOnly,
                impact,
                references));
            return;
        }

        Vector2 configuredLocal = marker.Position;
        category.Add(Descriptor(
            $"{groupId}.{id}",
            groupId,
            name,
            $"local={FormatVector(configuredLocal)}",
            "px",
            SafePath(marker),
            TransferParameterChangeClass.RequiresSceneReload,
            impact,
            references,
            () => $"global={FormatVector(marker.GlobalPosition)}"));
    }

    private static TransferParameterDescriptor Descriptor(
        string id,
        string groupId,
        string name,
        string config,
        string unit,
        string source,
        TransferParameterChangeClass changeClass,
        string impact,
        IEnumerable<string> references = null,
        Func<string> runtimeValueProvider = null)
    {
        return new TransferParameterDescriptor(
            id,
            groupId,
            name,
            config,
            unit,
            source,
            changeClass,
            impact,
            references,
            runtimeValueProvider);
    }

    private static string[] FindPathReferences(
        TransferMaskDemoController demo,
        string stationName)
    {
        return demo.PathsRoot.GetChildren()
            .OfType<TransferPathEdge>()
            .Where(edge => edge.FromStation.ToString() == stationName ||
                           edge.ToStation.ToString() == stationName)
            .Select(edge => edge.Name.ToString())
            .ToArray();
    }

    private static string[] FindRouteReferences(
        TransferMaskDemoController demo,
        string stationName)
    {
        List<string> references = new();
        for (int routeIndex = 0; routeIndex < demo.Routes.Count; routeIndex++)
        {
            TransferRouteDefinition route = demo.Routes[routeIndex];
            if (route?.Steps == null)
                continue;
            for (int stepIndex = 0; stepIndex < route.Steps.Count; stepIndex++)
            {
                TransferRouteStep step = route.Steps[stepIndex];
                if (step != null && step.Station.ToString() == stationName)
                {
                    references.Add(
                        $"{route.DisplayName}[{stepIndex}]/{step.ArrivalArm}");
                }
            }
        }
        return references.ToArray();
    }

    private static string[] FindRoutesUsingLeg(
        TransferMaskDemoController demo,
        TransferPathEdge edge)
    {
        List<string> references = new();
        foreach (TransferRouteDefinition route in demo.Routes)
        {
            if (route?.Steps == null)
                continue;
            for (int index = 1; index < route.Steps.Count; index++)
            {
                TransferRouteStep from = route.Steps[index - 1];
                TransferRouteStep to = route.Steps[index];
                if (from == null || to == null)
                    continue;
                if (edge.TryMatch(
                        from.Station,
                        to.Station,
                        to.ArrivalArm,
                        out _))
                {
                    references.Add($"{route.DisplayName}[{index - 1}→{index}]");
                }
            }
        }
        return references.ToArray();
    }

    private static string FormatEndpointResidual(
        TransferPathEdge edge,
        IReadOnlyDictionary<TransferStationId, TransferStationNode> stations)
    {
        if (!stations.TryGetValue(edge.FromStation, out TransferStationNode from) ||
            !stations.TryGetValue(edge.ToStation, out TransferStationNode to))
        {
            return "工位缺失";
        }
        float start = edge.SampleGlobal(0f, false).DistanceTo(from.GlobalPosition);
        float end = edge.SampleGlobal(1f, false).DistanceTo(to.GlobalPosition);
        return $"start={start:F3}, end={end:F3}";
    }

    private static Vector2 ComputePickupTcp(Node2D endEffector, Vector2 offset)
    {
        if (endEffector == null)
            return Vector2.Zero;
        return endEffector.GlobalPosition +
               PlanarArmKinematics.Rotate(offset, endEffector.GlobalRotation);
    }

    private static string FormatWristSnapshot(TransferWristSideSnapshot? snapshot)
    {
        if (!snapshot.HasValue || !snapshot.Value.IsValid)
            return "等待有效腕点采样";
        TransferWristSideSnapshot value = snapshot.Value;
        return $"{value.Region}; d={value.WristDistance:F3}px; " +
               $"signed={value.SignedWristDistance:F3}px";
    }

    private static string FormatRunState(TransferProgressSnapshot snapshot)
    {
        if (snapshot == null)
            return "等待首个快照";
        if (snapshot.IsPaused)
            return "已暂停";
        return snapshot.IsRunning ? "运行中" : "空闲";
    }

    private static string ReadRouteStation(
        TransferProgressSnapshot snapshot,
        int stepIndex)
    {
        if (snapshot?.Route?.Steps == null ||
            stepIndex < 0 ||
            stepIndex >= snapshot.Route.Steps.Count ||
            snapshot.Route.Steps[stepIndex] == null)
        {
            return "—";
        }
        return snapshot.Route.Steps[stepIndex].Station.ToString();
    }

    private static string SafePath(Node node)
    {
        if (node == null)
            return "未绑定";
        return node.IsInsideTree()
            ? node.GetPath().ToString()
            : node.Name.ToString();
    }

    private static string SanitizeId(string value)
    {
        return value.Replace('/', '.').Replace(':', '.').Replace(' ', '_');
    }

    private static string FormatVector(Vector2 value)
    {
        return $"({value.X:F2}, {value.Y:F2})";
    }

    private static string FormatAngle(float radians)
    {
        return $"{Mathf.RadToDeg(radians):F2}°";
    }

    private static string FormatNumber(float value)
    {
        return float.IsFinite(value) ? $"{value:F3}" : "N/A";
    }
}
