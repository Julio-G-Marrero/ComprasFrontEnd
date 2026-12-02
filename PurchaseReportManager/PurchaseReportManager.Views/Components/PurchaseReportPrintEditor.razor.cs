using Microsoft.AspNetCore.Components;
using PurchaseReportManager.ViewModels.Models;

namespace PurchaseReportManager.Views.Components;

public partial class PurchaseReportPrintEditor
{
    private const int MaxCatalogResults = 50;

    [Parameter] public List<PrintEditorItem>                  Items             { get; set; } = [];
    [Parameter] public string                                 GlobalNote        { get; set; } = string.Empty;
    [Parameter] public EventCallback<string>                  GlobalNoteChanged { get; set; }
    [Parameter] public IReadOnlyList<PurchaseReportLineModel> AllItems          { get; set; } = [];
    [Parameter] public EventCallback                          OnCancel          { get; set; }
    [Parameter] public EventCallback                          OnPrint           { get; set; }

    private bool   _showAddModal;
    private string _search      = string.Empty;
    private string _tableSearch = string.Empty;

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
        _showAddModal = true;
    }

    private void CloseAddModal() => _showAddModal = false;

    private void AddItem(PurchaseReportLineModel model)
    {
        if (Items.Any(e => e.Sku == model.Sku)) return;
        Items.Add(PrintEditorItem.From(model));
    }

    private void RemoveItem(PrintEditorItem item) => Items.Remove(item);
}
