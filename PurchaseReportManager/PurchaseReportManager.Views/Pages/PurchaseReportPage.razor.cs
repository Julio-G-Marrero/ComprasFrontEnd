using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using PurchaseReportManager.ViewModels.Abstractions;
using PurchaseReportManager.ViewModels.Models;

namespace PurchaseReportManager.Views.Pages;

public sealed partial class PurchaseReportPage : IDisposable
{
    [Inject] private IPurchaseReportViewModel Vm { get; set; } = default!;
    [Inject] private IJSRuntime JS { get; set; } = default!;

    private bool _showPrintEditor;
    private List<PrintEditorItem> _editorItems = [];
    private List<PrintEditorItem> _originalItems = [];
    private string _globalNote = string.Empty;

    private IReadOnlyList<PurchaseReportLineModel> PrintItems => Vm.FilteredItems;

    private string TenantDisplayName =>
        Vm.Tenants.FirstOrDefault(t => t.Id == Vm.SelectedTenantId)?.Name ?? Vm.SelectedTenantId;

    protected override async Task OnInitializedAsync()
    {
        Vm.StateChanged += HandleStateChanged;
        Vm.OnFailure += HandleFailure;
        await Vm.InitializeViewModel();
    }

    private async void HandleStateChanged()
    {
        await InvokeAsync(StateHasChanged);
    }

    private async void HandleFailure(string message) =>
        await InvokeAsync(StateHasChanged);

    private async Task HandleLoad()
    {
        await Vm.LoadAsync();
        StateHasChanged();
    }

    private void HandleClearFilters()
    {
        Vm.ClearFilters();
        StateHasChanged();
    }

    private void HandlePrint()
    {
        if (PrintItems.Count == 0) return;
        _originalItems = PrintItems.Select(PrintEditorItem.From).ToList();
        _editorItems   = PrintItems.Select(PrintEditorItem.From).ToList();
        _globalNote    = string.Empty;
        _showPrintEditor = true;
    }

    private void HandleEditorCancel()
    {
        _showPrintEditor = false;
    }

    private async Task HandleEditorPrint()
    {
        _showPrintEditor = false;
        await InvokeAsync(StateHasChanged);
        await Task.Delay(80);
        await JS.InvokeVoidAsync("print");
    }

    private void HandleRowClick(PurchaseReportLineModel item) => Vm.SelectItem(item);
    private void HandleCloseDetail() => Vm.ClearSelection();

    public void Dispose()
    {
        Vm.StateChanged -= HandleStateChanged;
        Vm.OnFailure -= HandleFailure;
    }
}
