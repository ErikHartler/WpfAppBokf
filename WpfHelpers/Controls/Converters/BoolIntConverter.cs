using System.Globalization;
using System.Windows.Data;

namespace WpfHelpers.Controls.Converters;

public sealed class BoolIntConverter : IValueConverter
{
    public static readonly BoolIntConverter Instance = new();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null or DBNull)
            return false;
        if (value is bool b)
            return b;
        return System.Convert.ToInt64(value, CultureInfo.InvariantCulture) != 0;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => value is true ? 1L : 0L;
}
