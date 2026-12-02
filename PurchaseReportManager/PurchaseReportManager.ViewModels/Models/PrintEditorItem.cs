namespace PurchaseReportManager.ViewModels.Models;

public sealed class PrintEditorItem
{
    private decimal _originalPackages;

    public string Sku             { get; set; } = string.Empty;
    public string Description     { get; set; } = string.Empty;
    public string Family          { get; set; } = string.Empty;
    public string SubFamily       { get; set; } = string.Empty;
    public decimal UnitsPerPackage { get; set; }
    public decimal Quantity       { get; set; }

    public decimal Packages =>
        UnitsPerPackage > 0 ? Math.Ceiling(Quantity / UnitsPerPackage) : _originalPackages;

    public static PrintEditorItem From(PurchaseReportLineModel m) => new()
    {
        Sku              = m.Sku,
        Description      = m.Description,
        Family           = m.Family,
        SubFamily        = m.SubFamily,
        UnitsPerPackage  = m.UnitsPerPackage,
        Quantity         = m.SuggestedQuantity,
        _originalPackages = m.SuggestedPackages,
    };
}
