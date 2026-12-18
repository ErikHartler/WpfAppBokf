using System.Globalization;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;

namespace WpfAppBokf
{
    public static class App
    {
        public static void Log(Exception? exception) => AvaloniaAppBokf.App.Log(exception);
    }
}

namespace WpfAppBokf.Controls
{
    /// <summary>Compatibility helpers used by the shared Access form logic.</summary>
    public static class FormViewBase
    {
        public static string Normalize(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "";
            string decomposed = name.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(decomposed.Length);
            foreach (char character in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
                    continue;
                if (char.IsLetterOrDigit(character))
                    builder.Append(char.ToLowerInvariant(character));
            }
            return builder.ToString();
        }

        public static void Info(string message) => ShowMessage("Information", message, confirm: false, warning: false);
        public static void Warn(string message) => ShowMessage("Administration", message, confirm: false, warning: true);
        public static bool Confirm(string message) => ShowMessage("Bekräfta", message, confirm: true, warning: true);

        private static bool ShowMessage(string title, string message, bool confirm, bool warning)
        {
            bool? accepted = null;
            var owner = WpfAppBokf.AccessApp.ActiveWindow;
            var window = new Window
            {
                Title = title,
                Width = 430,
                SizeToContent = SizeToContent.Height,
                WindowStartupLocation = owner == null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner,
                CanResize = false,
                ShowInTaskbar = false
            };
            var panel = new StackPanel { Margin = new Thickness(18), Spacing = 16 };
            panel.Children.Add(new TextBlock { Text = message, TextWrapping = Avalonia.Media.TextWrapping.Wrap });
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8 };
            if (confirm)
            {
                var yes = new Button { Content = "Ja", MinWidth = 78 };
                yes.Click += (_, _) => { accepted = true; window.Close(); };
                buttons.Children.Add(yes);
            }
            var close = new Button { Content = confirm ? "Nej" : "Stäng", MinWidth = 78 };
            close.Click += (_, _) => { accepted = false; window.Close(); };
            buttons.Children.Add(close);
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
            return accepted == true;
        }
    }
}
