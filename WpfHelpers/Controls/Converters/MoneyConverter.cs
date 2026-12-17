using System.Globalization;
using System.Windows.Data;

namespace WpfHelpers.Controls.Converters;

public sealed class MoneyConverter : IValueConverter
{
    public static readonly MoneyConverter Instance = new();
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("sv-SE");

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null or DBNull)
            return "";
        if (value is string s)
            return s;
        double d = System.Convert.ToDouble(value, Culture);
        return d.ToString("N2", Culture);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string? s = System.Convert.ToString(value, Culture)?.Trim().Replace(" ", "").Replace("kr", "");
        if (string.IsNullOrEmpty(s))
            return DBNull.Value;
        if (double.TryParse(s, NumberStyles.Any, Culture, out double d))
            return d;
        if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out d))
            return d;
        return Binding.DoNothing;
    }
}
