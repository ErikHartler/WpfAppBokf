using System.Data;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using WpfHelpers.Controls;
using WpfHelpers.Data;
using WpfHelpers.Reports;
using WpfHelpers.Views;

namespace WpfHelpers;

/// <summary>Central entry point for opening forms, reports, queries and shell commands.</summary>
public class AccessApp
{
    private static readonly List<FormWindow> Windows = [];

    public static Window? MainWindow { get; set; }

    public  AccessForm? OpenForm(AbstractFormLogicRegistry formLogicRegistry, string name, string? where = null, bool modal = false)
    {
        var model = FormStore.Load(name);
        if (model == null)
        {
            FormViewBase.Warn($"Formuläret '{name}' finns inte i den konverterade applikationen.");
            return null;
        }

        try
        {
            var form = new AccessForm(model, formLogicRegistry);
            var window = new FormWindow(form, where)
            {
                Owner = modal ? MainWindow : null,
                WindowStartupLocation = modal && MainWindow != null
                    ? WindowStartupLocation.CenterOwner
                    : WindowStartupLocation.CenterScreen
            };
            window.Closed += (_, _) => Windows.Remove(window);
            Windows.Add(window);

            if (modal)
                window.ShowDialog();
            else
                window.Show();
            return form;
        }
        catch (Exception ex)
        {
            AppHelper.Log(ex);
            FormViewBase.Warn($"Kunde inte öppna formuläret '{name}'.\n\n{ex.Message}");
            return null;
        }
    }

    /// <summary>Access' Forms!form!field lookup used by lookup queries.</summary>
    public static object? ResolveField(string formName, string fieldName)
    {
        string wanted = FormViewBase.Normalize(formName);
        for (int i = Windows.Count - 1; i >= 0; i--)
        {
            var window = Windows[i];
            if (FormViewBase.Normalize(window.Form.Model.Name) != wanted)
                continue;
            return window.Form.Field(fieldName);
        }
        return null;
    }

    public static void OpenReport(string name, string? where = null)
    {
        try
        {
            if (ConvertedReports.Open(name, where))
                return;
        }
        catch (Exception ex)
        {
            AppHelper.Log(ex);
            FormViewBase.Warn($"Kunde inte skapa rapporten '{name}'.\n\n{ex.Message}");
            return;
        }

        string title = Db.Lookup("Benamning", "Rapport", "lower(Rapport)=lower(@n)", name) as string ?? name;
        string filter = string.IsNullOrWhiteSpace(where) ? "" : $"\nFilter: {where}";
        MessageBox.Show(
            $"Rapporten \"{title}\" ({name}) är ännu inte konverterad.{filter}\n\n" +
            "Formulären är konverterade i första hand; rapporterna kan läggas till senare.",
            "Rapport", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public static void OpenQuery(string name)
    {
        try
        {
            if (!IsObject(name))
            {
                FormViewBase.Warn($"Frågan '{name}' finns inte i den konverterade databasen.");
                return;
            }
            var table = Db.Connection.Query($"SELECT * FROM \"{name.Replace("\"", "\"\"")}\"");
            ShowTable(name, table);
        }
        catch (Exception ex)
        {
            AppHelper.Log(ex);
            FormViewBase.Warn($"Kunde inte köra frågan '{name}'.\n\n{ex.Message}");
        }
    }

    public static void ShowTable(string title, DataTable table)
    {
        var window = new Window
        {
            Title = title,
            Width = 900,
            Height = 550,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Content = new DataGrid
            {
                ItemsSource = table.DefaultView,
                AutoGenerateColumns = true,
                IsReadOnly = true,
                CanUserAddRows = false,
                Margin = new Thickness(4)
            }
        };
        window.Show();
    }

    public static void RunShell(string command)
    {
        try
        {
            Process.Start(new ProcessStartInfo(command) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            AppHelper.Log(ex);
            FormViewBase.Warn($"Kunde inte starta '{command}'.\n\n{ex.Message}");
        }
    }

    private static bool IsObject(string name)
    {
        object? type = Db.Connection.Scalar(
            "SELECT type FROM sqlite_master WHERE name=@n COLLATE NOCASE LIMIT 1", name);
        return type is string;
    }

    public static FormWindow? FindWindow(string formName)
    {
        string wanted = FormViewBase.Normalize(formName);
        return Windows.FirstOrDefault(w => FormViewBase.Normalize(w.Form.Model.Name) == wanted);
    }
}
