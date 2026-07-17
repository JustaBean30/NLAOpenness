using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using TiaPortalOpenness.Application.CrossReferences;

namespace TiaPortalOpenness.Desktop;

public sealed class TreeNodeViewModel : INotifyPropertyChanged
{
    private bool _isSelected;

    public TreeNodeViewModel(EngineeringTreeNode model)
    {
        Model = model;
        Children = new ObservableCollection<TreeNodeViewModel>(model.Children.Select(child => new TreeNodeViewModel(child)));
    }

    public EngineeringTreeNode Model { get; }

    public string Name => Model.Name;

    public string FullPath => Model.FullPath;

    public string? DataType => Model.DataType;

    public EngineeringNodeKind Kind => Model.Kind;

    public ObservableCollection<TreeNodeViewModel> Children { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value)
            {
                return;
            }

            _isSelected = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public IEnumerable<TreeNodeViewModel> Flatten()
    {
        yield return this;

        foreach (TreeNodeViewModel child in Children)
        {
            foreach (TreeNodeViewModel descendant in child.Flatten())
            {
                yield return descendant;
            }
        }
    }

    private void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
