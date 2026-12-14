using System.Globalization;
using System.Windows.Data;

namespace WpfAppBokf.Controls.Converters;

public sealed class IntConverter : IValueConverter
{
    public static readonly IntConverter Instance = new();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null or DBNull)
            return "";
        return System.Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string? s = System.Convert.ToString(value, culture)?.Trim();
        if (string.IsNullOrEmpty(s))
            return DBNull.Value;
        return long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out long l) ? l : Binding.DoNothing;
    }
}
