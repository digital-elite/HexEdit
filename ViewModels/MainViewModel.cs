using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using HexEdit.Models;
using Microsoft.Win32;

namespace HexEdit.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private string _filePath = string.Empty;
    private long _fileSize;
    private bool _isFileOpen;
    private readonly FileBuffer _fileBuffer = new();

    public MainViewModel()
    {
        OpenCommand = new RelayCommand(ExecuteOpen);
        CloseCommand = new RelayCommand(ExecuteClose, () => IsFileOpen);
        ExitCommand = new RelayCommand(ExecuteExit);
    }

    public string FilePath
    {
        get => _filePath;
        private set => SetProperty(ref _filePath, value);
    }

    public long FileSize
    {
        get => _fileSize;
        private set => SetProperty(ref _fileSize, value);
    }

    public bool IsFileOpen
    {
        get => _isFileOpen;
        private set => SetProperty(ref _isFileOpen, value);
    }

    public FileBuffer FileBuffer => _fileBuffer;

    public ICommand OpenCommand { get; }
    public ICommand CloseCommand { get; }
    public ICommand ExitCommand { get; }

    private void ExecuteOpen()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Open File",
            Filter = "All Files (*.*)|*.*"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                _fileBuffer.Load(dialog.FileName);
                FilePath = dialog.FileName;
                FileSize = _fileBuffer.Length;
                IsFileOpen = true;
                OnPropertyChanged(nameof(FileBuffer));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening file: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void ExecuteClose()
    {
        _fileBuffer.Clear();
        FilePath = string.Empty;
        FileSize = 0;
        IsFileOpen = false;
        OnPropertyChanged(nameof(FileBuffer));
    }

    private void ExecuteExit()
    {
        Application.Current.Shutdown();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
