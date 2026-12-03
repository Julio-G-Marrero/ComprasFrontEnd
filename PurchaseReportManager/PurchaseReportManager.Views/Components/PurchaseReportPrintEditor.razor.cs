using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using PurchaseReportManager.ViewModels.Models;

namespace PurchaseReportManager.Views.Components;

public partial class PurchaseReportPrintEditor
{
    private const int MaxCatalogResults = 50;
    private const decimal DefaultAddQuantity = 1;

    [Parameter] public List<PrintEditorItem>                  Items             { get; set; } = [];
    [Parameter] public string                                 GlobalNote        { get; set; } = string.Empty;
    [Parameter] public EventCallback<string>                  GlobalNoteChanged { get; set; }
    [Parameter] public IReadOnlyList<PurchaseReportLineModel> AllItems          { get; set; } = [];
    [Parameter] public EventCallback                          OnCancel          { get; set; }
    [Parameter] public EventCallback                          OnPrint           { get; set; }

    private bool   _showAddModal;
    private string _search      = string.Empty;
    private string _tableSearch = string.Empty;
    private readonly Dictionary<string, decimal> _pendingQuantities = [];

    private IEnumerable<PrintEditorItem> VisibleItems =>
        string.IsNullOrWhiteSpace(_tableSearch)
            ? Items
            : Items.Where(x => Matches(x.Sku, x.Description, x.Family, _tableSearch));

    private HashSet<string> IncludedSkus => Items.Select(x => x.Sku).ToHashSet();

    private List<PurchaseReportLineModel> CatalogResults =>
        AllItems
            .Where(x => string.IsNullOrWhiteSpace(_search) || Matches(x.Sku, x.Description, x.Family, _search))
            .Take(MaxCatalogResults)
            .ToList();

    private static bool Matches(string sku, string description, string family, string term) =>
        sku.Contains(term, StringComparison.OrdinalIgnoreCase) ||
        description.Contains(term, StringComparison.OrdinalIgnoreCase) ||
        family.Contains(term, StringComparison.OrdinalIgnoreCase);

    private void OpenAddModal()
    {
        _search = string.Empty;
        _pendingQuantities.Clear();
        _showAddModal = true;
    }

    private void CloseAddModal() => _showAddModal = false;

    private decimal PendingQuantity(string sku) =>
        _pendingQuantities.TryGetValue(sku, out var qty) ? qty : DefaultAddQuantity;

    private decimal QuantityInReport(string sku) =>
        Items.FirstOrDefault(x => x.Sku == sku)?.Quantity ?? 0;

    private void SetPendingQuantity(string sku, object? value) =>
        _pendingQuantities[sku] = decimal.TryParse(value?.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var qty)
            ? qty
            : 0;

    private void HandleQuantityKey(KeyboardEventArgs e, PurchaseReportLineModel model)
    {
        if (e.Key == "Enter" && PendingQuantity(model.Sku) > 0) AddItem(model);
    }

    private void AddItem(PurchaseReportLineModel model)
    {
        var quantity = PendingQuantity(model.Sku);
        if (quantity <= 0 || Items.Any(e => e.Sku == model.Sku)) return;

        var item = PrintEditorItem.From(model);
        item.Quantity = quantity;
        Items.Add(item);
        _pendingQuantities.Remove(model.Sku);
    }

    private void RemoveItem(PrintEditorItem item) => Items.Remove(item);
}
