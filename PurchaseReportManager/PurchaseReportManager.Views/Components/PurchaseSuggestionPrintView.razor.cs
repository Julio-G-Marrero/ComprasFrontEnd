using Microsoft.AspNetCore.Components;
using PurchaseReportManager.ViewModels.Models;

namespace PurchaseReportManager.Views.Components;

public partial class PurchaseSuggestionPrintView
{
    [Parameter] public IReadOnlyList<PrintEditorItem> Items      { get; set; } = [];
    [Parameter] public IReadOnlyList<PrintEditorItem> Original   { get; set; } = [];
    [Parameter] public string                         BranchName { get; set; } = string.Empty;
    [Parameter] public string                         Family     { get; set; } = string.Empty;
    [Parameter] public string                         SubFamily  { get; set; } = string.Empty;
    [Parameter] public string                         Note       { get; set; } = string.Empty;

    private readonly string _fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

    private enum ChangeKind { Unchanged, Modified, Added }

    private sealed record PrintRow(PrintEditorItem Item, ChangeKind Kind, decimal OriginalQuantity);

    private sealed record ChangeView(
        List<PrintRow> Rows,
        List<PrintEditorItem> Removed,
        int Added,
        int Modified,
        int Unchanged);

    private ChangeView BuildView()
    {
        var originalBySku = Original
            .GroupBy(x => x.Sku)
            .ToDictionary(g => g.Key, g => g.First());

        var rows = Items
            .Select(item => originalBySku.TryGetValue(item.Sku, out var before)
                ? new PrintRow(item, item.Quantity == before.Quantity ? ChangeKind.Unchanged : ChangeKind.Modified, before.Quantity)
                : new PrintRow(item, ChangeKind.Added, 0))
            .ToList();

        var currentSkus = Items.Select(x => x.Sku).ToHashSet();
        var removed = originalBySku.Values.Where(x => !currentSkus.Contains(x.Sku)).ToList();

        return new ChangeView(
            rows,
            removed,
            rows.Count(r => r.Kind == ChangeKind.Added),
            rows.Count(r => r.Kind == ChangeKind.Modified),
            rows.Count(r => r.Kind == ChangeKind.Unchanged));
    }
}
