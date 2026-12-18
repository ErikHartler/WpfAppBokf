using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;
using WpfAppBokf.Controls;

namespace WpfAppBokf.Views.Logic;

public static class Prompt
{
    public static string? Show(string title, string label, string initial = "")
    {
        string? result = null;
        var owner = WpfAppBokf.AccessApp.ActiveWindow;
        var window = new Window
        {
            Title = title,
            Width = 390,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = owner == null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false
        };
        var panel = new StackPanel { Margin = new Thickness(14), Spacing = 10 };
        panel.Children.Add(new TextBlock { Text = label, TextWrapping = Avalonia.Media.TextWrapping.Wrap });
        var input = new TextBox { Text = initial };
        panel.Children.Add(input);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8 };
        var ok = new Button { Content = "OK", MinWidth = 75 };
        var cancel = new Button { Content = "Avbryt", MinWidth = 75 };
        ok.Click += (_, _) => { result = input.Text; window.Close(); };
        cancel.Click += (_, _) => window.Close();
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        panel.Children.Add(buttons);
        window.Content = panel;

        if (owner != null)
            owner.IsEnabled = false;
        window.Closed += (_, _) =>
        {
            if (owner != null)
                owner.IsEnabled = true;
        };
        window.Show();
        var frame = new DispatcherFrame();
        window.Closed += (_, _) => frame.Continue = false;
        Dispatcher.UIThread.PushFrame(frame);
        return result;
    }

    public static DateTime? Date(string title, string label, DateTime? initial = null)
    {
        string? text = Show(title, label, (initial ?? DateTime.Today).ToString("yyyy-MM-dd"));
        if (string.IsNullOrWhiteSpace(text)) return null;
        if (DateTime.TryParse(text, CultureInfo.GetCultureInfo("sv-SE"), DateTimeStyles.None, out var date) ||
            DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            return date;
        FormViewBase.Warn($"Ogiltigt datum: {text}");
        return null;
    }

    public static double? Amount(string title, string label, double initial)
    {
        string? text = Show(title, label, initial.ToString("0.00", CultureInfo.GetCultureInfo("sv-SE")));
        if (string.IsNullOrWhiteSpace(text)) return null;
        string normalized = text.Trim().Replace(" ", "");
        if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.GetCultureInfo("sv-SE"), out double amount) ||
            double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out amount))
            return amount;
        FormViewBase.Warn($"Ogiltigt belopp: {text}");
        return null;
    }
}
