# HexEdit

A modern WPF-based hex editor for Windows, built with .NET 10.0. HexEdit allows you to view and analyze binary files in a traditional hex editor format with offset addresses, hexadecimal byte values, and ASCII representation.

## Features

- **Traditional Hex View**: Classic hex editor layout with offset, hex bytes, and ASCII columns
- **16-Byte Row Display**: Standard 16 bytes per row with 8+8 grouping for easy reading
- **Virtualized Display**: Efficient rendering using WPF virtualization for large files
- **MVVM Architecture**: Clean separation of concerns following the Model-View-ViewModel pattern
- **Modern .NET**: Built on .NET 10.0 with WPF

## Screenshots

![HexEdit Interface](screenshot.png)
*Example of HexEdit displaying a binary file*

## Requirements

- Windows OS
- .NET 10.0 SDK or Runtime

## Installation

### From Source

1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/HexEdit.git
   cd HexEdit
   ```

2. Build the project:
   ```bash
   dotnet build
   ```

3. Run the application:
   ```bash
   dotnet run
   ```

### Building a Release

To create a release build:
```bash
dotnet build -c Release
```

Or use the included batch file:
```bash
buildrelease.cmd
```

## Usage

1. Launch HexEdit
2. Click **File > Open** or use the menu to select a binary file
3. View the file in hex format with three columns:
   - **Offset**: Memory address in hexadecimal
   - **Hex View**: Byte values in hexadecimal (grouped 8+8)
   - **ASCII View**: Printable ASCII characters (32-126), dots for non-printable

### Keyboard Shortcuts

- **Ctrl+O**: Open file
- **Ctrl+W**: Close current file
- **Alt+F4**: Exit application

## Architecture

HexEdit follows the MVVM pattern:

- **Model**: `FileBuffer` manages binary file data in memory
- **ViewModel**: `MainViewModel` handles application state and commands
- **View**: `MainWindow` and `HexViewer` control define the UI

For detailed architecture documentation, see [Architecture.md](Architecture.md).

## Current Limitations

- Files are loaded entirely into memory, limiting maximum file size to available RAM
- Read-only viewing (editing functionality not yet implemented)

## Development

### Project Structure

```
HexEdit/
├── App.xaml/App.xaml.cs          # Application entry point
├── MainWindow.xaml/.cs           # Main window
├── Models/
│   └── FileBuffer.cs             # Binary file data management
├── ViewModels/
│   ├── MainViewModel.cs          # Application state and commands
│   └── RelayCommand.cs           # ICommand implementation
├── Controls/
│   └── HexViewer.xaml/.cs        # Hex display control
└── Converters/
    └── ByteToHexConverter.cs     # Byte conversion utilities
```

### Building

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

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Roadmap

- [ ] Hex editing capabilities (modify bytes)
- [ ] Search and replace functionality
- [ ] File comparison (diff)
- [ ] Large file support with memory mapping
- [ ] Bookmark/annotation support
- [ ] Export selections to various formats

## Author

Leon Smit

## Acknowledgments

Built with .NET and WPF
