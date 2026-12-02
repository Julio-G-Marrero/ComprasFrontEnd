namespace PurchaseReportManager.ViewModels.Models;

public sealed class PrintEditorItem
{
    public string Sku         { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Family      { get; set; } = string.Empty;
    public string SubFamily   { get; set; } = string.Empty;
    public decimal Packages   { get; set; }
    public decimal Quantity   { get; set; }

    public static PrintEditorItem From(PurchaseReportLineModel m) => new()
    {
        Sku         = m.Sku,
        Description = m.Description,
        Family      = m.Family,
        SubFamily   = m.SubFamily,
        Packages    = m.SuggestedPackages,
        Quantity    = m.SuggestedQuantity,
    };
}
