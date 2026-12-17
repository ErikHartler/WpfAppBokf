using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfHelpers.Views;

namespace WpfHelpers.Controls;

/// <summary>Access-style record navigation bar.</summary>
public sealed class RecordNavigator : Border
{
    private readonly FormViewBase _form;
    private readonly TextBlock _position = new() { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 8, 0) };
    private readonly Button _first = MakeButton("|◄", "Första posten");
    private readonly Button _prev = MakeButton("◄", "Föregående post");
    private readonly Button _next = MakeButton("►", "Nästa post");
    private readonly Button _last = MakeButton("►|", "Sista posten");
    private readonly Button _new = MakeButton("Ny", "Lägg till ny post");
    private readonly Button _save = MakeButton("Spara", "Spara ändringar i formulär och underformulär");
    private readonly Button _delete = MakeButton("Radera", "Radera aktuell post");

    public RecordNavigator(FormViewBase form)
    {
        _form = form;
        if (form is AccessForm accessForm && !accessForm.CanAddRecords)
            _new.Visibility = Visibility.Collapsed;
        Background = new SolidColorBrush(Color.FromRgb(0xF0, 0xF2, 0xF5));
        BorderBrush = new SolidColorBrush(Color.FromRgb(0xC7, 0xCD, 0xD4));
        BorderThickness = new Thickness(0, 1, 0, 0);
        Padding = new Thickness(6, 4, 6, 4);

        var panel = new StackPanel { Orientation = Orientation.Horizontal };
        panel.Children.Add(_first);
        panel.Children.Add(_prev);
        panel.Children.Add(_next);
        panel.Children.Add(_last);
        panel.Children.Add(new Border { Width = 10 });
        panel.Children.Add(_new);
        panel.Children.Add(_save);
        panel.Children.Add(_delete);
        panel.Children.Add(_position);
        Child = panel;

        _first.Click += (_, _) => Run(() => form.RecordCursor?.MoveFirst());
        _prev.Click += (_, _) => Run(() => form.RecordCursor?.MovePrevious());
        _next.Click += (_, _) => Run(() => form.RecordCursor?.MoveNext());
        _last.Click += (_, _) => Run(() => form.RecordCursor?.MoveLast());
        _new.Click += (_, _) => Run(() => form.RecordCursor?.AddNew());
        _save.Click += (_, _) => Run(() => form.SavePendingChanges());
        _delete.Click += (_, _) =>
        {
            if (!FormViewBase.Confirm("Vill du radera den aktuella posten?"))
                return;
            Run(() => form.RecordCursor?.DeleteCurrent());
        };

        if (form.RecordCursor != null)
        {
            var cursor = form.RecordCursor;
            cursor.CurrentChanged += (_, _) => UpdateState();
            cursor.ListChanged += (_, _) => UpdateState();
        }
        form.ChangesChanged += (_, _) => UpdateState();
        UpdateState();
    }

    private void Run(Action action)
    {
        try
        {
            action();
            UpdateState();
        }
        catch (Exception ex)
        {
            AppHelper.Log(ex);
            FormViewBase.Warn(ex.Message);
        }
    }

    private void UpdateState()
    {
        var cursor = _form.RecordCursor;
        if (cursor == null)
        {
            _position.Text = "Obunden";
            foreach (var b in new[] { _first, _prev, _next, _last, _new, _save, _delete })
                b.IsEnabled = false;
            return;
        }

        _position.Text = cursor.Count == 0 ? "Inga poster" : $"Post {cursor.Position} av {cursor.Count}";
        bool editable = !cursor.IsReadOnly;
        _new.IsEnabled = editable &&
            (_form is not AccessForm accessForm || accessForm.CanAddRecords);
        _save.IsEnabled = (editable || _form is AccessForm) && _form.HasPendingChanges;
        _delete.IsEnabled = editable && cursor.Count > 0;
        _first.IsEnabled = _prev.IsEnabled = cursor.Position > 1;
        _next.IsEnabled = _last.IsEnabled = cursor.Position < cursor.Count;
    }

    private static Button MakeButton(string text, string tip) => new()
    {
        Content = text,
        MinWidth = 30,
        Height = 26,
        Margin = new Thickness(0, 0, 2, 0),
        Padding = new Thickness(4, 0, 4, 0),
        ToolTip = tip
    };
}
