using Godot;
using System;
using System.Collections.Generic;

public partial class TransferAdaptiveParameterPanel : CanvasLayer
{
    [ExportGroup("Data bindings")]
    [Export] public TransferMaskDemoController Demo { get; set; }
    [Export] public TransferAdaptiveStationSizingController Sizing { get; set; }
    [Export] public Node DisplayStationsRoot { get; set; }
    [Export] public Node LayerSwitchersRoot { get; set; }
    [Export] public Node SceneAssetsRoot { get; set; }
    [Export] public Node CalibrationRoot { get; set; }
    [Export] public Node EquipmentRoot { get; set; }

    [ExportGroup("UI bindings")]
    [Export] public Button OpenButton { get; set; }
    [Export] public Control ModalRoot { get; set; }
    [Export] public Button CloseButton { get; set; }
    [Export] public Tree CategoryTree { get; set; }
    [Export] public Label CategoryTitle { get; set; }
    [Export] public Label CategorySummary { get; set; }
    [Export] public GridContainer ParameterGrid { get; set; }
    [Export] public Label ImpactValue { get; set; }
    [Export] public Label ReferencesValue { get; set; }
    [Export] public Label CatalogStatus { get; set; }

    public TransferParameterCatalog Catalog { get; private set; }
    public bool IsOpen => ModalRoot?.Visible ?? false;
    public bool IsCatalogReady => Catalog != null;
    public int RuntimeRefreshCount { get; private set; }
    public string SelectedCategoryId { get; private set; } = string.Empty;

    private readonly TransferParameterRuntimeContext _runtime = new();
    private readonly Dictionary<TreeItem, string> _categoryIds = new();
    private readonly Dictionary<string, TreeItem> _treeItemsByCategory = new(
        StringComparer.Ordinal);
    private readonly Dictionary<string, Label> _runtimeLabels = new(
        StringComparer.Ordinal);
    private TransferParameterCategory _selectedCategory;
    private bool _eventsBound;

    public override void _Ready()
    {
        if (ModalRoot != null)
            ModalRoot.Visible = false;
        BindEvents();
        CallDeferred(MethodName.InitializeCatalog);
    }

    public override void _ExitTree()
    {
        UnbindEvents();
    }

    public override void _Process(double delta)
    {
        if (!IsOpen || _selectedCategory == null)
            return;

        foreach (TransferParameterDescriptor descriptor in
                 _selectedCategory.Parameters)
        {
            if (!_runtimeLabels.TryGetValue(descriptor.Id, out Label label) ||
                !GodotObject.IsInstanceValid(label))
            {
                continue;
            }

            string value = descriptor.ReadRuntimeValue();
            if (label.Text != value)
                label.Text = value;
        }

        RuntimeRefreshCount++;
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (!IsOpen ||
            @event is not InputEventKey keyEvent ||
            !keyEvent.Pressed ||
            keyEvent.Echo ||
            keyEvent.Keycode != Key.Escape)
        {
            return;
        }

        ClosePanel();
        GetViewport().SetInputAsHandled();
    }

    public void InitializeCatalog()
    {
        if (Catalog != null)
            return;

        TransferParameterCatalogSource source = new()
        {
            Demo = Demo,
            Sizing = Sizing,
            DisplayStationsRoot = DisplayStationsRoot,
            LayerSwitchersRoot = LayerSwitchersRoot,
            SceneAssetsRoot = SceneAssetsRoot,
            CalibrationRoot = CalibrationRoot,
            EquipmentRoot = EquipmentRoot,
            Runtime = _runtime
        };
        if (!TransferParameterCatalogBuilder.TryBuild(
                source,
                out TransferParameterCatalog catalog,
                out string error))
        {
            if (CatalogStatus != null)
                CatalogStatus.Text = $"参数目录构建失败：{error}";
            GD.PushError($"[AdaptiveParameterPanel] {error}");
            return;
        }

        Catalog = catalog;
        BuildCategoryTree();
        if (CatalogStatus != null)
        {
            int parameterCount = 0;
            foreach (TransferParameterCategory category in Catalog.Categories)
                parameterCount += category.Parameters.Count;
            CatalogStatus.Text =
                $"只读目录 · {Catalog.Categories.Count} 个分组 · " +
                $"{parameterCount} 个参数";
        }
        SelectCategory("overview");
    }

    public void OpenPanel()
    {
        if (Catalog == null)
            InitializeCatalog();
        if (Catalog == null || ModalRoot == null)
            return;

        ModalRoot.Visible = true;
        CategoryTree?.GrabFocus();
    }

    public void ClosePanel()
    {
        if (ModalRoot != null)
            ModalRoot.Visible = false;
        OpenButton?.GrabFocus();
    }

    public bool SelectCategory(string categoryId)
    {
        if (Catalog == null ||
            !Catalog.TryGetCategory(categoryId, out TransferParameterCategory category))
        {
            return false;
        }

        _selectedCategory = category;
        SelectedCategoryId = category.Id;
        if (_treeItemsByCategory.TryGetValue(category.Id, out TreeItem item) &&
            CategoryTree?.GetSelected() != item)
        {
            item.Select(0);
        }
        if (CategoryTitle != null)
            CategoryTitle.Text = category.DisplayName;
        if (CategorySummary != null)
            CategorySummary.Text = category.Summary;
        BuildParameterRows(category);
        return true;
    }

    private void BindEvents()
    {
        if (_eventsBound)
            return;
        if (OpenButton != null)
            OpenButton.Pressed += OpenPanel;
        if (CloseButton != null)
            CloseButton.Pressed += ClosePanel;
        if (CategoryTree != null)
            CategoryTree.ItemSelected += OnCategorySelected;
        if (Demo != null)
            Demo.ProgressChanged += OnProgressChanged;
        _eventsBound = true;
    }

    private void UnbindEvents()
    {
        if (!_eventsBound)
            return;
        if (OpenButton != null)
            OpenButton.Pressed -= OpenPanel;
        if (CloseButton != null)
            CloseButton.Pressed -= ClosePanel;
        if (CategoryTree != null)
            CategoryTree.ItemSelected -= OnCategorySelected;
        if (Demo != null)
            Demo.ProgressChanged -= OnProgressChanged;
        _eventsBound = false;
    }

    private void OnProgressChanged(TransferProgressSnapshot snapshot)
    {
        _runtime.LatestSnapshot = snapshot;
    }

    private void BuildCategoryTree()
    {
        if (CategoryTree == null || Catalog == null)
            return;

        CategoryTree.Clear();
        _categoryIds.Clear();
        _treeItemsByCategory.Clear();
        CategoryTree.HideRoot = true;
        TreeItem root = CategoryTree.CreateItem();
        Dictionary<string, TreeItem> itemsById = new(StringComparer.Ordinal);
        foreach (TransferParameterCategory category in Catalog.Categories)
        {
            TreeItem parent = root;
            if (!string.IsNullOrEmpty(category.ParentId) &&
                itemsById.TryGetValue(category.ParentId, out TreeItem parentItem))
            {
                parent = parentItem;
            }

            TreeItem item = CategoryTree.CreateItem(parent);
            item.SetText(0, category.DisplayName);
            item.SetTooltipText(0, category.Summary);
            itemsById[category.Id] = item;
            _categoryIds[item] = category.Id;
            _treeItemsByCategory[category.Id] = item;
            if (category.Id == "overview")
                item.Select(0);
        }
    }

    private void OnCategorySelected()
    {
        TreeItem selected = CategoryTree?.GetSelected();
        if (selected != null &&
            _categoryIds.TryGetValue(selected, out string categoryId))
        {
            SelectCategory(categoryId);
        }
    }

    private void BuildParameterRows(TransferParameterCategory category)
    {
        if (ParameterGrid == null)
            return;

        foreach (Node child in ParameterGrid.GetChildren())
        {
            ParameterGrid.RemoveChild(child);
            child.QueueFree();
        }
        _runtimeLabels.Clear();

        AddHeaderCell("参数 / Parameter", 250f);
        AddHeaderCell("配置值 / Config", 250f);
        AddHeaderCell("实时值 / Runtime", 230f);
        AddHeaderCell("单位", 70f);
        AddHeaderCell("来源 / Source", 245f);
        AddHeaderCell("变更等级", 100f);

        foreach (TransferParameterDescriptor descriptor in category.Parameters)
        {
            Button parameterButton = new()
            {
                Text = descriptor.DisplayName,
                Flat = true,
                Alignment = HorizontalAlignment.Left,
                CustomMinimumSize = new Vector2(250f, 36f),
                TooltipText = "查看该参数的影响链和引用对象"
            };
            parameterButton.Pressed += () => ShowDescriptorDetails(descriptor);
            ParameterGrid.AddChild(parameterButton);

            AddValueCell(descriptor.ConfigValue, 250f);
            Label runtimeLabel = AddValueCell(
                descriptor.ReadRuntimeValue(),
                230f);
            _runtimeLabels[descriptor.Id] = runtimeLabel;
            AddValueCell(descriptor.Unit, 70f);
            AddValueCell(descriptor.Source, 245f);
            AddValueCell(descriptor.ChangeClass.ToDisplayText(), 100f);
        }

        if (category.Parameters.Count > 0)
            ShowDescriptorDetails(category.Parameters[0]);
        else
            ShowNoParameterDetails();
    }

    private void AddHeaderCell(string text, float minimumWidth)
    {
        Label label = new()
        {
            Text = text,
            CustomMinimumSize = new Vector2(minimumWidth, 36f),
            VerticalAlignment = VerticalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        label.AddThemeFontSizeOverride("font_size", 14);
        ParameterGrid.AddChild(label);
    }

    private Label AddValueCell(string text, float minimumWidth)
    {
        Label label = new()
        {
            Text = text ?? "—",
            CustomMinimumSize = new Vector2(minimumWidth, 36f),
            VerticalAlignment = VerticalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            TooltipText = text ?? "—"
        };
        label.AddThemeFontSizeOverride("font_size", 13);
        ParameterGrid.AddChild(label);
        return label;
    }

    private void ShowDescriptorDetails(TransferParameterDescriptor descriptor)
    {
        if (ImpactValue != null)
        {
            ImpactValue.Text = string.IsNullOrWhiteSpace(descriptor.ImpactChain)
                ? "无额外影响链。"
                : descriptor.ImpactChain;
        }
        if (ReferencesValue != null)
        {
            ReferencesValue.Text = descriptor.References.Count == 0
                ? "无显式引用对象。"
                : string.Join("  ·  ", descriptor.References);
        }
    }

    private void ShowNoParameterDetails()
    {
        if (ImpactValue != null)
            ImpactValue.Text = "当前分组没有参数。";
        if (ReferencesValue != null)
            ReferencesValue.Text = "无。";
    }
}
