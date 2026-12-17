using System.Globalization;
using System.Windows.Data;

namespace WpfHelpers.Controls.Converters;

public sealed class ShortDateConverter : IValueConverter
{
    public static readonly ShortDateConverter Instance = new();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null or DBNull)
            return "";
        if (value is DateTime dt)
            return dt.ToString("yyyy-MM-dd");
        string s = System.Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            return d.ToString("yyyy-MM-dd");
        return s;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string? s = System.Convert.ToString(value, culture)?.Trim();
        if (string.IsNullOrEmpty(s))
            return DBNull.Value;
        if (DateTime.TryParse(s, CultureInfo.GetCultureInfo("sv-SE"), DateTimeStyles.None, out var d) ||
            DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
            return d.ToString("yyyy-MM-dd");
        return Binding.DoNothing;
    }
}
