namespace WpfAppBokf.Views;

public sealed class ControlModel
{
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public string Section { get; set; } = "";
    public int Left { get; set; }
    public int Top { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public string Caption { get; set; } = "";
    public string ControlSource { get; set; } = "";
    public string RowSource { get; set; } = "";
    public string RowSourceType { get; set; } = "";
    public string SourceObject { get; set; } = "";
    public string LinkMasterFields { get; set; } = "";
    public string LinkChildFields { get; set; } = "";
    public string Format { get; set; } = "";
    public string InputMask { get; set; } = "";
    public string ColumnWidths { get; set; } = "";
    public string ControlTipText { get; set; } = "";
    public string StatusBarText { get; set; } = "";
    public string DefaultValue { get; set; } = "";
    public string ForeColor { get; set; } = "";
    public string BackColor { get; set; } = "";
    public string BorderColor { get; set; } = "";
    public string OnClick { get; set; } = "";
    public string OnDblClick { get; set; } = "";
    public string AfterUpdate { get; set; } = "";
    public string BeforeUpdate { get; set; } = "";
    public string OnChange { get; set; } = "";
    public string OnEnter { get; set; } = "";
    public string OnExit { get; set; } = "";
    public int BoundColumn { get; set; } = 1;
    public int ColumnCount { get; set; }
    public bool Visible { get; set; } = true;
    public bool Enabled { get; set; } = true;
    public bool Locked { get; set; }
    public bool Bold { get; set; }
    public int FontSize { get; set; }
    public int TextAlign { get; set; }
    public int BackStyle { get; set; } = 1;
    public int BorderStyle { get; set; } = 1;

    public double LeftPx => Left / 15.0;
    public double TopPx => Top / 15.0;
    public double WidthPx => Width / 15.0;
    public double HeightPx => Height / 15.0;

    /// <summary>Access' default font size is 8 points.</summary>
    public double FontPx => FontSize > 0 ? FontSize * 96.0 / 72.0 : 11.0;

    public bool HasEvent(string name) => name switch
    {
        "Click" => OnClick.Contains("Event Procedure", StringComparison.OrdinalIgnoreCase),
        "DblClick" => OnDblClick.Contains("Event Procedure", StringComparison.OrdinalIgnoreCase),
        "AfterUpdate" => AfterUpdate.Contains("Event Procedure", StringComparison.OrdinalIgnoreCase),
        "BeforeUpdate" => BeforeUpdate.Contains("Event Procedure", StringComparison.OrdinalIgnoreCase),
        "Change" => OnChange.Contains("Event Procedure", StringComparison.OrdinalIgnoreCase),
        "Enter" => OnEnter.Contains("Event Procedure", StringComparison.OrdinalIgnoreCase),
        "Exit" => OnExit.Contains("Event Procedure", StringComparison.OrdinalIgnoreCase),
        _ => false
    };
}
