using System.Globalization;
using System.Windows.Data;

namespace WpfAppBokf.Controls.Converters;

public sealed class NumberConverter : IValueConverter
{
    public static readonly NumberConverter Instance = new();
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("sv-SE");

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null or DBNull)
            return "";
        if (value is string s)
            return s;
        return System.Convert.ToDouble(value, Culture).ToString("0.##", Culture);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string? s = System.Convert.ToString(value, Culture)?.Trim().Replace(" ", "");
        if (string.IsNullOrEmpty(s))
            return DBNull.Value;
        var numberStyle = NumberStyles.Any;
        if (double.TryParse(s, numberStyle, Culture, out double d) ||
            double.TryParse(s, numberStyle, CultureInfo.InvariantCulture, out d))
        {
            return targetType == typeof(long) || targetType == typeof(int) ? (object)(long)d : d;
        }
        return Binding.DoNothing;
    }
}
