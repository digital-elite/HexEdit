using System.Globalization;
using System.Windows.Data;

namespace HexEdit.Converters;

/// <summary>
/// Converts a byte value to its two-character hex representation.
/// </summary>
public class ByteToHexConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is byte b)
            return b.ToString("X2");
        return "??";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
