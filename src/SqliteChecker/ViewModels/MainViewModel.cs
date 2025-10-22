using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SqliteChecker.Models;
using SqliteChecker.Services;

namespace SqliteChecker.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ISqliteService _sqliteService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private string? databasePath;

    [ObservableProperty]
    private bool isConnected;

    public ObservableCollection<TableInfo> Tables { get; } = new();

    public MainViewModel(ISqliteService sqliteService, IDialogService dialogService)
    {
        _sqliteService = sqliteService;
        _dialogService = dialogService;
    }

    [RelayCommand]
    private async Task OpenDatabaseAsync()
    {
        var path = _dialogService.OpenDatabaseFile();
        if (string.IsNullOrWhiteSpace(path))
            return;

        DatabasePath = path;
        IsConnected = await _sqliteService.CanOpenAsync(path);
        if (IsConnected)
        {
            await LoadTablesAsync();
        }
    }

    [RelayCommand]
    private async Task LoadTablesAsync()
    {
        if (string.IsNullOrWhiteSpace(DatabasePath))
            return;

        var items = await _sqliteService.GetTablesAsync(DatabasePath);
        Tables.Clear();
        foreach (var t in items)
            Tables.Add(t);
    }
}