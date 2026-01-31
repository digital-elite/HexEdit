using System.ComponentModel;
using System.Windows;
using HexEdit.ViewModels;

namespace HexEdit;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        if (DataContext is MainViewModel vm)
        {
            vm.PropertyChanged += OnViewModelPropertyChanged;
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.FileBuffer))
        {
            HexViewerControl.RefreshDisplay();
        }
    }
}
