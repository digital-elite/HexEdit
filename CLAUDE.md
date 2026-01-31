# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

HexEdit is a WPF-based hex editor application built with .NET 10.0. It allows users to open binary files and view them in a traditional hex editor format with offset addresses, hexadecimal byte values, and ASCII representation.

## Build and Run Commands

```bash
# Build the application
dotnet build

# Run the application
dotnet run

# Build in Release mode
dotnet build -c Release

# Clean build artifacts
dotnet clean
```

## Architecture

### MVVM Pattern
The application follows the Model-View-ViewModel (MVVM) pattern:

- **Model**: `FileBuffer` (Models/FileBuffer.cs) manages binary file data in memory
- **ViewModel**: `MainViewModel` (ViewModels/MainViewModel.cs) handles application state and commands
- **View**: `MainWindow.xaml` and `HexViewer` control define the UI

### Key Components

**FileBuffer (Models/FileBuffer.cs)**
- Loads entire file into memory using `File.ReadAllBytes()`
- Provides `GetBytes(offset, count)` method for row-based data retrieval
- Note: Current implementation loads entire file into memory, limiting file size to available RAM

**HexViewer Control (Controls/HexViewer.xaml.cs)**
- Custom UserControl that displays hex data in a virtualized ListView
- Uses `ObservableCollection<HexLine>` for data binding
- Each `HexLine` represents 16 bytes (one row) with:
  - Offset address (8 hex digits)
  - Hex byte display (grouped 8+8 with extra spacing)
  - ASCII representation (printable chars 32-126, dots for others)
- `RefreshDisplay()` method rebuilds entire display when FileBuffer changes
- Uses WPF virtualization for performance with large files

**MainViewModel (ViewModels/MainViewModel.cs)**
- Implements `INotifyPropertyChanged` with helper methods
- Exposes three commands: OpenCommand, CloseCommand, ExitCommand
- Uses `RelayCommand` for command implementation
- Property change notification triggers `MainWindow.OnViewModelPropertyChanged` → `HexViewer.RefreshDisplay()`

**Data Flow**
1. User selects File > Open
2. `MainViewModel.ExecuteOpen()` calls `FileBuffer.Load()`
3. ViewModel notifies `FileBuffer` property changed
4. `MainWindow` listens to ViewModel property changes
5. `MainWindow.OnViewModelPropertyChanged()` calls `HexViewer.RefreshDisplay()`
6. HexViewer rebuilds `ObservableCollection<HexLine>` from FileBuffer data

### Project Structure
```
HexEdit/
├── App.xaml/App.xaml.cs          # Application entry point
├── MainWindow.xaml/.cs           # Main window, listens to ViewModel changes
├── Models/
│   └── FileBuffer.cs             # Binary file data management
├── ViewModels/
│   ├── MainViewModel.cs          # Application state and commands
│   └── RelayCommand.cs           # ICommand implementation
├── Controls/
│   └── HexViewer.xaml/.cs        # Hex display control with virtualization
└── Converters/
    └── ByteToHexConverter.cs     # Byte to hex string converter (currently unused)
```

## Important Implementation Details

- **View Refresh Mechanism**: MainWindow acts as a bridge between ViewModel and HexViewer. When FileBuffer changes, MainWindow's PropertyChanged handler explicitly calls `HexViewer.RefreshDisplay()` because dependency property changes alone don't trigger the refresh.

- **16-Byte Row Layout**: The hex viewer displays exactly 16 bytes per row with formatting `XX XX XX XX XX XX XX XX  XX XX XX XX XX XX XX XX` (note the extra space after 8th byte).

- **Memory Limitations**: Files are loaded entirely into memory. For very large files, this may cause memory issues.

- **Nullable Reference Types**: Project has `<Nullable>enable</Nullable>`, so handle null checks appropriately.
