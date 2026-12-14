using System.Globalization;
using System.Windows.Data;

namespace WpfAppBokf.Controls;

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
        var d = System.Convert.ToDouble(value, Culture);
        return d.ToString("N2", Culture);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var s = System.Convert.ToString(value, Culture)?.Trim().Replace(" ", "").Replace("kr", "");
        if (string.IsNullOrEmpty(s))
            return DBNull.Value;
        if (double.TryParse(s, NumberStyles.Any, Culture, out var d))
            return d;
        if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out d))
            return d;
        return Binding.DoNothing;
    }
}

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
        var s = System.Convert.ToString(value, Culture)?.Trim().Replace(" ", "");
        if (string.IsNullOrEmpty(s))
            return DBNull.Value;
        var numberStyle = NumberStyles.Any;
        if (double.TryParse(s, numberStyle, Culture, out var d) ||
            double.TryParse(s, numberStyle, CultureInfo.InvariantCulture, out d))
        {
            return targetType == typeof(long) || targetType == typeof(int) ? (object)(long)d : d;
        }
        return Binding.DoNothing;
    }
}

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
        var s = System.Convert.ToString(value, culture)?.Trim();
        if (string.IsNullOrEmpty(s))
            return DBNull.Value;
        return long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var l) ? l : Binding.DoNothing;
    }
}

public sealed class ShortDateConverter : IValueConverter
{
    public static readonly ShortDateConverter Instance = new();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null or DBNull)
            return "";
        if (value is DateTime dt)
            return dt.ToString("yyyy-MM-dd");
        var s = System.Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            return d.ToString("yyyy-MM-dd");
        return s;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var s = System.Convert.ToString(value, culture)?.Trim();
        if (string.IsNullOrEmpty(s))
            return DBNull.Value;
        if (DateTime.TryParse(s, CultureInfo.GetCultureInfo("sv-SE"), DateTimeStyles.None, out var d) ||
            DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
            return d.ToString("yyyy-MM-dd");
        return Binding.DoNothing;
    }
}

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
