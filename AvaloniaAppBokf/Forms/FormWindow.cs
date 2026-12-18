using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using WpfAppBokf.Controls;
using WpfAppBokf.Views;
using WpfAppBokf;

namespace AvaloniaAppBokf.Forms;

public sealed class FormWindow : Window
{
    public AccessForm Form { get; }
    public AccessFormView View { get; }
    private readonly Button _save = new() { Content = "Spara", MinWidth = 72 };
    private readonly TextBlock _position = new() { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0) };

    public FormWindow(AccessForm form)
    {
        Form = form;
        View = form.View ?? new AccessFormView(form);
        Title = form.FormCaption;
        Width = Math.Clamp(form.Model.WidthPx + 50, 520, 1500);
        Height = Math.Clamp(form.Model.HeightPx + 100, 360, 1000);
        MinWidth = 450;
        MinHeight = 300;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        View.SetCloseAction(Close);

        var root = new Grid { RowDefinitions = new RowDefinitions("*,Auto") };
        root.Children.Add(View);
        Grid.SetRow(View, 0);

        var footer = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Spacing = 3,
            Margin = new Thickness(4),
            Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#EEF1F5"))
        };
        Button first = MakeButton("|◄", "Första posten");
        Button previous = MakeButton("◄", "Föregående post");
        Button next = MakeButton("►", "Nästa post");
        Button last = MakeButton("►|", "Sista posten");
        Button add = MakeButton("Ny", "Lägg till ny post");
        Button delete = MakeButton("Radera", "Radera aktuell post");
        Button close = MakeButton("Stäng", "Stäng formuläret");
        foreach (Button button in new[] { first, previous, next, last, add, _save, delete, close })
            footer.Children.Add(button);
        footer.Children.Add(_position);
        Grid.SetRow(footer, 1);
        root.Children.Add(footer);
        Content = root;

        first.Click += (_, _) => Form.RecordCursor?.MoveFirst();
        previous.Click += (_, _) => Form.RecordCursor?.MovePrevious();
        next.Click += (_, _) => Form.RecordCursor?.MoveNext();
        last.Click += (_, _) => Form.RecordCursor?.MoveLast();
        add.Click += (_, _) => Form.RecordCursor?.AddNew();
        delete.Click += (_, _) =>
        {
            if (FormViewBase.Confirm("Vill du radera den aktuella posten?"))
                Form.RecordCursor?.DeleteCurrent();
        };
        _save.Click += (_, _) => Save();
        close.Click += (_, _) => Close();

        if (!form.Model.NavigationButtons)
        {
            foreach (Button button in new[] { first, previous, next, last, add, _save, delete })
                button.IsVisible = false;
        }
        if (!form.Model.AllowAdditions) add.IsVisible = false;
        if (!form.Model.AllowDeletions) delete.IsVisible = false;

        if (form.RecordCursor is { } cursor)
        {
            cursor.CurrentChanged += (_, _) => UpdateState(first, previous, next, last, add, delete);
            cursor.ListChanged += (_, _) => UpdateState(first, previous, next, last, add, delete);
        }
        form.ChangesChanged += (_, _) => UpdateState(first, previous, next, last, add, delete);
        View.ChangesChanged += (_, _) => UpdateState(first, previous, next, last, add, delete);
        Closed += (_, _) => AccessApp.RemoveWindow(this);
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.S && e.KeyModifiers.HasFlag(KeyModifiers.Control))
            {
                Save();
                e.Handled = true;
            }
        };
        UpdateState(first, previous, next, last, add, delete);
    }

    private void Save()
    {
        try { Form.SavePendingChanges(); }
        catch (Exception ex)
        {
            AvaloniaAppBokf.App.Log(ex);
            FormViewBase.Warn(ex.Message);
        }
    }

    private void UpdateState(Button first, Button previous, Button next, Button last, Button add, Button delete)
    {
        var cursor = Form.RecordCursor;
        if (cursor == null)
        {
            _position.Text = "Obundet formulär";
            _save.IsEnabled = false;
            return;
        }
        _position.Text = cursor.Count == 0 ? "Inga poster" : $"Post {cursor.Position} av {cursor.Count}";
        _save.IsEnabled = !cursor.IsReadOnly && Form.HasPendingChanges;
        add.IsEnabled = Form.Model.AllowAdditions && !cursor.IsReadOnly;
        delete.IsEnabled = Form.Model.AllowDeletions && !cursor.IsReadOnly && cursor.Count > 0;
        first.IsEnabled = previous.IsEnabled = cursor.Position > 1;
        next.IsEnabled = last.IsEnabled = cursor.Position < cursor.Count;
    }

    private static Button MakeButton(string text, string toolTip)
    {
        var button = new Button { Content = text, MinWidth = 34, Padding = new Thickness(6, 3) };
        ToolTip.SetTip(button, toolTip);
        return button;
    }
}
