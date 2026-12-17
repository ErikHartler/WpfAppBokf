using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfHelpers.Controls;
using WpfHelpers.Views;

namespace WpfHelpers;

/// <summary>The common window shell used for every converted Access form.</summary>
public sealed class FormWindow : Window
{
    public AccessForm Form { get; }

    public FormWindow(AccessForm form, string? where = null)
    {
        Form = form;
        Title = form.FormCaption;
        Width = Math.Clamp(form.PreferredWidth + 34, 380, 1500);
        Height = Math.Clamp(form.PreferredHeight + (form.HasNavigation ? 82 : 48), 260, 950);
        MinWidth = 320;
        MinHeight = 220;
        bool scaleFormContents = true;
        if (scaleFormContents)
            ResizeMode = ResizeMode.CanResize;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        ShowInTaskbar = true;

        FrameworkElement contentHost = scaleFormContents
            ? new Viewbox
            {
                Child = form,
                Stretch = System.Windows.Media.Stretch.Fill,
                StretchDirection = StretchDirection.Both,
                Margin = new Thickness(0)
            }
            : new ScrollViewer
        {
            Content = form,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Padding = new Thickness(6),
            Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xF4, 0xF5, 0xF7))
        };
        var outer = new Grid();
        outer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        outer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRow(contentHost, 0);
        outer.Children.Add(contentHost);

        var bottom = new DockPanel { LastChildFill = true };
        var close = new Button
        {
            Content = "Stäng",
            Width = 70,
            Height = 26,
            Margin = new Thickness(6, 4, 6, 4),
            HorizontalAlignment = HorizontalAlignment.Right
        };
        close.Click += (_, _) => Close();
        DockPanel.SetDock(close, Dock.Right);
        bottom.Children.Add(close);
        if (form.HasNavigation)
            bottom.Children.Add(new RecordNavigator(form));
        Grid.SetRow(bottom, 1);
        outer.Children.Add(bottom);

        Content = outer;

        if (!string.IsNullOrWhiteSpace(where))
        {
            try
            {
                form.ApplyWhere(where);
            }
            catch (Exception ex)
            {
                AppHelper.Log(ex);
                FormViewBase.Warn($"Kunde inte filtrera formuläret:\n{ex.Message}");
            }
        }

        PreviewKeyDown += OnPreviewKeyDown;
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.S)
        {
            Form.Commit();
            e.Handled = true;
        }
        else if (e.Key == Key.F5)
        {
            try { Form.Requery(); }
            catch (Exception ex) {
                AppHelper.Log(ex); 
            }
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && !Form.HasNavigation)
        {
            Close();
            e.Handled = true;
        }
    }
}
