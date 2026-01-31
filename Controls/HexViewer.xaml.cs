using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using HexEdit.Models;

namespace HexEdit.Controls;

/// <summary>
/// Represents a single row in the hex viewer (16 bytes).
/// </summary>
public class HexLine
{
    public string Address { get; }
    public string HexDisplay { get; }
    public string AsciiDisplay { get; }

    public HexLine(long offset, byte[] bytes)
    {
        Address = offset.ToString("X8");
        HexDisplay = FormatHex(bytes);
        AsciiDisplay = FormatAscii(bytes);
    }

    private static string FormatHex(byte[] bytes)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < 16; i++)
        {
            if (i < bytes.Length)
                sb.Append(bytes[i].ToString("X2"));
            else
                sb.Append("  ");

            if (i == 7)
                sb.Append("  "); // Extra space between groups
            else if (i < 15)
                sb.Append(' ');
        }
        return sb.ToString();
    }

    private static string FormatAscii(byte[] bytes)
    {
        var sb = new StringBuilder();
        foreach (byte b in bytes)
        {
            if (b >= 32 && b <= 126)
                sb.Append((char)b);
            else
                sb.Append('.');
        }
        return sb.ToString();
    }
}

public partial class HexViewer : UserControl
{
    public static readonly DependencyProperty FileBufferProperty =
        DependencyProperty.Register(
            nameof(FileBuffer),
            typeof(FileBuffer),
            typeof(HexViewer),
            new PropertyMetadata(null, OnFileBufferChanged));

    public FileBuffer? FileBuffer
    {
        get => (FileBuffer?)GetValue(FileBufferProperty);
        set => SetValue(FileBufferProperty, value);
    }

    private readonly ObservableCollection<HexLine> _lines = [];

    public HexViewer()
    {
        InitializeComponent();
        HexListView.ItemsSource = _lines;
    }

    private static void OnFileBufferChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is HexViewer viewer)
            viewer.RefreshDisplay();
    }

    public void RefreshDisplay()
    {
        _lines.Clear();

        if (FileBuffer == null || FileBuffer.Length == 0)
        {
            EmptyStateText.Visibility = Visibility.Visible;
            HexListView.Visibility = Visibility.Collapsed;
            return;
        }

        EmptyStateText.Visibility = Visibility.Collapsed;
        HexListView.Visibility = Visibility.Visible;

        const int bytesPerRow = 16;
        long totalRows = (FileBuffer.Length + bytesPerRow - 1) / bytesPerRow;

        for (long row = 0; row < totalRows; row++)
        {
            long offset = row * bytesPerRow;
            byte[] rowBytes = FileBuffer.GetBytes(offset, bytesPerRow);
            _lines.Add(new HexLine(offset, rowBytes));
        }
    }
}
