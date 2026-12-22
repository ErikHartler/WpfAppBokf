using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace WpfAppBokf.Views.Logic;

/// <summary>Small modal prompt used where the Access application used InputBox.</summary>
public static class Prompt
{
    public static string? Show(string title, string label, string initial = "")
    {
        var window = new Window
        {
            Title = title,
            Width = 380,
            SizeToContent = SizeToContent.Height,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false
        };
        var active = Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
        if (active != null && active != window)
            window.Owner = active;

        var panel = new StackPanel { Margin = new Thickness(12) };
        panel.Children.Add(new TextBlock
        {
            Text = label,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 6)
        });
        var box = new TextBox { Text = initial, Margin = new Thickness(0, 0, 0, 10), Padding = new Thickness(4, 3, 4, 3) };
        panel.Children.Add(box);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var ok = new Button { Content = "OK", Width = 75, IsDefault = true, Margin = new Thickness(0, 0, 6, 0) };
        var cancel = new Button { Content = "Avbryt", Width = 75, IsCancel = true };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        panel.Children.Add(buttons);
        window.Content = panel;

        string? result = null;
        ok.Click += (_, _) => { result = box.Text; window.Close(); };
        window.Loaded += (_, _) => { box.SelectAll(); box.Focus(); };
        window.ShowDialog();
        return result;
    }

    public static DateTime? Date(string title, string label, DateTime? initial = null)
    {
        string? text = Show(title, label, (initial ?? DateTime.Today).ToString("yyyy-MM-dd"));
        if (string.IsNullOrWhiteSpace(text))
            return null;
        if (DateTime.TryParse(text, CultureInfo.GetCultureInfo("sv-SE"), DateTimeStyles.None, out var d) ||
            DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
            return d;
        MessageBox.Show($"Ogiltigt datum: {text}", "Administration", MessageBoxButton.OK, MessageBoxImage.Warning);
        return null;
    }

    public static double? Amount(string title, string label, double initial)
    {
        string? text = Show(title, label, initial.ToString("0.00", CultureInfo.GetCultureInfo("sv-SE")));
        if (string.IsNullOrWhiteSpace(text))
            return null;
        string s = text.Trim().Replace(" ", "");
        if (double.TryParse(s, NumberStyles.Any, CultureInfo.GetCultureInfo("sv-SE"), out double d) ||
            double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out d))
            return d;
        MessageBox.Show($"Ogiltigt belopp: {text}", "Administration", MessageBoxButton.OK, MessageBoxImage.Warning);
        return null;
    }
}
