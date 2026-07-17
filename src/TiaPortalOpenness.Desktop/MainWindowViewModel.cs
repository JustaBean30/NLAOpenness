using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Win32;
using TiaPortalOpenness.Application.CrossReferences;

namespace TiaPortalOpenness.Desktop;

public sealed class MainWindowViewModel : INotifyPropertyChanged
{
    private readonly ICrossReferenceDataSource _dataSource;
    private readonly ICrossReferenceExporter _exporter;
    private string _statusText = "Ready";

    public MainWindowViewModel(ICrossReferenceDataSource dataSource, ICrossReferenceExporter exporter)
    {
        _dataSource = dataSource;
        _exporter = exporter;

        LoadProjectCommand = new AsyncRelayCommand(LoadProjectAsync);
        LoadSelectedDataBlocksCommand = new AsyncRelayCommand(LoadSelectedDataBlocksAsync);
        LoadCrossReferencesCommand = new AsyncRelayCommand(LoadCrossReferencesAsync);
        ExportCommand = new AsyncRelayCommand(ExportAsync);
    }

    public ObservableCollection<TreeNodeViewModel> ProjectTree { get; } = [];
    public ObservableCollection<TreeNodeViewModel> MemberTree { get; } = [];
    public ObservableCollection<CrossReferenceRow> CrossReferences { get; } = [];

    public AsyncRelayCommand LoadProjectCommand { get; }
    public AsyncRelayCommand LoadSelectedDataBlocksCommand { get; }
    public AsyncRelayCommand LoadCrossReferencesCommand { get; }
    public AsyncRelayCommand ExportCommand { get; }

    public string StatusText
    {
        get => _statusText;
        private set
        {
            if (_statusText == value)
            {
                return;
            }

            _statusText = value;
            OnPropertyChanged();
        }
    }

    private async Task LoadProjectAsync()
    {
        StatusText = "Loading project tree...";
        IReadOnlyList<EngineeringTreeNode> nodes = await _dataSource.LoadProjectTreeAsync(CancellationToken.None);
        Replace(ProjectTree, nodes.Select(node => new TreeNodeViewModel(node)));
        StatusText = "Project tree loaded";
    }

    private async Task LoadSelectedDataBlocksAsync()
    {
        string[] selectedIds = ProjectTree
            .SelectMany(node => node.Flatten())
            .Where(node => node.Kind == EngineeringNodeKind.DataBlock && node.IsSelected)
            .Select(node => node.Model.Id)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        if (selectedIds.Length == 0)
        {
            StatusText = "Select at least one data block";
            return;
        }

        StatusText = "Loading DB members...";
        IReadOnlyList<EngineeringTreeNode> members = await _dataSource.LoadDataBlockMembersAsync(selectedIds, CancellationToken.None);
        Replace(MemberTree, members.Select(node => new TreeNodeViewModel(node)));
        CrossReferences.Clear();
        StatusText = $"Loaded {selectedIds.Length} data block(s)";
    }

    private async Task LoadCrossReferencesAsync()
    {
        string[] selectedPaths = MemberTree
            .SelectMany(node => node.Flatten())
            .Where(node => node.IsSelected && node.Kind is EngineeringNodeKind.Tag or EngineeringNodeKind.Struct)
            .Select(node => node.FullPath)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        if (selectedPaths.Length == 0)
        {
            StatusText = "Select at least one tag or struct";
            return;
        }

        StatusText = "Loading table rows...";
        IReadOnlyList<CrossReferenceRow> rows = await _dataSource.GetCrossReferencesAsync(selectedPaths, CancellationToken.None);
        Replace(CrossReferences, rows);
        StatusText = $"Loaded {rows.Count} row(s)";
    }

    private async Task ExportAsync()
    {
        if (CrossReferences.Count == 0)
        {
            StatusText = "There are no rows to export";
            return;
        }

        var dialog = new SaveFileDialog
        {
            Title = "Export DB member rows",
            Filter = "Excel workbook (*.xlsx)|*.xlsx",
            DefaultExt = ".xlsx",
            FileName = $"DbMembers_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        StatusText = "Exporting Excel...";
        await _exporter.ExportAsync(dialog.FileName, CrossReferences.ToArray(), CancellationToken.None);
        StatusText = $"Exported: {dialog.FileName}";
    }

    private static void Replace<T>(ObservableCollection<T> target, IEnumerable<T> source)
    {
        target.Clear();
        foreach (T item in source)
        {
            target.Add(item);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
