using Microsoft.AspNetCore.Components;
using PurchaseReportManager.ViewModels.Models;

namespace PurchaseReportManager.Views.Components;

public partial class PurchaseReportPrintEditor
{
    [Parameter] public List<PrintEditorItem>                  Items             { get; set; } = [];
    [Parameter] public string                                 GlobalNote        { get; set; } = string.Empty;
    [Parameter] public EventCallback<string>                  GlobalNoteChanged { get; set; }
    [Parameter] public IReadOnlyList<PurchaseReportLineModel> AllItems          { get; set; } = [];
    [Parameter] public EventCallback                          OnCancel          { get; set; }
    [Parameter] public EventCallback                          OnPrint           { get; set; }

    private bool   _showAddModal;
    private string _search = string.Empty;

    private IEnumerable<PurchaseReportLineModel> SearchResults =>
        string.IsNullOrWhiteSpace(_search)
            ? AllItems.Where(x => !Items.Any(e => e.Sku == x.Sku)).Take(30)
            : AllItems
                .Where(x => !Items.Any(e => e.Sku == x.Sku) &&
                            (x.Sku.Contains(_search, StringComparison.OrdinalIgnoreCase) ||
                             x.Description.Contains(_search, StringComparison.OrdinalIgnoreCase)))
                .Take(30);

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
