using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using WpfAppBokf.Controls;
using WpfAppBokf.Data;
using WpfAppBokf.Views;

namespace WpfAppBokf;

public partial class MainWindow : Window
{
    private readonly string _user = Db.CurrentUser;

    public MainWindow()
    {
        InitializeComponent();
        BuildMenu();
        FillStartPage();
        UpdateHeader();
        Db.DatabaseChanged += (_, _) => UpdateHeader();
        Activated += (_, _) => UpdateHeader();
    }

    private void UpdateHeader()
    {
        Title = Db.Setups.Title;
        StatusCompany.Text = Db.Setups.Company;
        StatusUser.Text = $"Användare: {_user}";
        StatusDatabase.Text = Db.DatabasePath;
        CompanyTitle.Text = Db.Setups.Company;
        CompanyInfo.Text =
            $"Organisationsnummer {Db.Setups.OrgNumber}   ·   Bokföringsår {Db.Setups.From:yyyy}-{Db.Setups.To:yyyy}";
    }

    private void FillStartPage()
    {
        AddQuickButton("Fakturaregistrering", "frm_Faktura");
        AddQuickButton("Kundregister", "frm_Kund");
        AddQuickButton("Verifikationer", "frm_Verifikation");
        AddQuickButton("Leverantörer", "frm_Leverantor");
        AddQuickButton("Leverantörsfakturor", "frm_LevFaktura");
        AddQuickButton("Projekt", "frm_Projekt");
        AddQuickButton("Huvudbok", "frmHuvudBok");
        AddQuickButton("Inställningar", "frm_Inställningar");
#if WINDOWS
        AddQuickButton("Importera från Access", () => AccessDatabaseImporter.ImportAccessDatabase(@"C:\erikAdm\bokföring\AB2026\AdminDBProd.mdb"));
#endif
    }

    private void AddQuickButton(string text, string form)
        => AddQuickButton(text, () => AccessApp.OpenForm(form));

    private void AddQuickButton(string text, Action onClick)
    {
        var button = new Button
        {
            Content = text,
            Width = 185,
            Height = 40,
            Margin = new Thickness(0, 0, 10, 10),
            HorizontalContentAlignment = HorizontalAlignment.Left,
            Padding = new Thickness(10, 0, 10, 0)
        };
        button.Click += (_, _) => onClick();
        QuickButtons.Children.Add(button);
    }

    

    // ------------------------------------------------------------------ menu

    private void BuildMenu()
    {
        try
        {
            var items = Db.Connection.Query(
                "SELECT M.Meny, M.Beskrivning AS MenyBeskrivning, M.Presentationsordning, " +
                "       V.Menyvalsnr, V.Menyval, V.Form, V.Report, V.Query, V.ShellFunction " +
                "FROM Meny M " +
                "JOIN Menyval V ON V.Meny = M.Meny " +
                "JOIN Menyval_Person P ON P.Menyvalsnummer = V.Menyvalsnr " +
                "WHERE P.MakeCmd = 1 AND lower(P.Anvandare) = lower(@u) " +
                "ORDER BY M.Presentationsordning, V.Menyval",
                _user);

            foreach (var group in items.Rows.Cast<DataRow>()
                         .GroupBy(static r => Convert.ToString(r["Meny"], CultureInfo.InvariantCulture) ?? ""))
            {
                var first = group.First();
                string? header = Convert.ToString(first["MenyBeskrivning"], CultureInfo.InvariantCulture);
                if (string.IsNullOrWhiteSpace(header))
                    header = group.Key;
                var menu = new MenuItem { Header = header };
                foreach (var row in group)
                    menu.Items.Add(BuildMenuItem(row));
                MainMenu.Items.Add(menu);
            }
        }
        catch (Exception ex)
        {
            App.Log(ex);
            FormViewBase.Warn($"Kunde inte läsa menyn.\n\n{ex.Message}");
        }

        MainMenu.Items.Add(new Separator());
        MainMenu.Items.Add(BuildFormsMenu());
        MainMenu.Items.Add(BuildQueriesMenu());
        MainMenu.Items.Add(BuildReportsMenu());
    }

    private static MenuItem BuildMenuItem(DataRow row)
    {
        string text = Convert.ToString(row["Menyval"], CultureInfo.InvariantCulture) ?? "";
        var item = new MenuItem { Header = text };
        string form = Convert.ToString(row["Form"], CultureInfo.InvariantCulture) ?? "";
        string report = Convert.ToString(row["Report"], CultureInfo.InvariantCulture) ?? "";
        string query = Convert.ToString(row["Query"], CultureInfo.InvariantCulture) ?? "";
        string shell = Convert.ToString(row["ShellFunction"], CultureInfo.InvariantCulture) ?? "";
        long number = Convert.ToInt64(row["Menyvalsnr"], CultureInfo.InvariantCulture);

        item.Click += (_, _) =>
        {
            try
            {
                if (form.Length > 0)
                    AccessApp.OpenForm(form);
                else if (report.Length > 0)
                    AccessApp.OpenReport(report);
                else if (query.Length > 0)
                    AccessApp.OpenQuery(query);
                else if (shell.Length > 0)
                    AccessApp.RunShell(shell);
                UpdateUsage(number);
            }
            catch (Exception ex)
            {
                App.Log(ex);
                FormViewBase.Warn(ex.Message);
            }
        };
        return item;
    }

    private static void UpdateUsage(long menyvalsnummer)
    {
        try
        {
            Db.Connection.Execute(
                "UPDATE Menyval_Person SET AnvandAntal = COALESCE(AnvandAntal,0) + 1, AnvandSenast = @now " +
                "WHERE Menyvalsnummer = @n AND lower(Anvandare) = lower(@u)",
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), menyvalsnummer, Db.CurrentUser);
        }
        catch (Exception ex)
        {
            App.Log(ex);
        }
    }

    private static MenuItem BuildFormsMenu()
    {
        var menu = new MenuItem { Header = "Formulär" };
        foreach (string? name in FormStore.Names.OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase))
        {
            var model = FormStore.Load(name);
            string header = model == null || string.IsNullOrWhiteSpace(model.Caption)
                ? name
                : $"{model.Caption}  ({model.Name})";
            var item = new MenuItem { Header = header };
            string form = model?.Name ?? name;
            item.Click += (_, _) => AccessApp.OpenForm(form);
            menu.Items.Add(item);
        }
        return menu;
    }

    private static MenuItem BuildQueriesMenu()
    {
        var menu = new MenuItem { Header = "Frågor och vyer" };
        try
        {
            var table = Db.Connection.Query(
                "SELECT name FROM sqlite_master WHERE type='view' AND name NOT LIKE 'v_Lookup%' ORDER BY name");
            foreach (DataRow row in table.Rows)
            {
                string name = Convert.ToString(row["name"], CultureInfo.InvariantCulture) ?? "";
                var item = new MenuItem { Header = name };
                item.Click += (_, _) => AccessApp.OpenQuery(name);
                menu.Items.Add(item);
            }
        }
        catch (Exception ex)
        {
            App.Log(ex);
        }
        return menu;
    }

    private static MenuItem BuildReportsMenu()
    {
        var menu = new MenuItem { Header = "Rapporter" };
        try
        {
            var table = Db.Connection.Query("SELECT Rapport, Benamning FROM Rapport ORDER BY Rapport");
            foreach (DataRow row in table.Rows)
            {
                string name = Convert.ToString(row["Rapport"], CultureInfo.InvariantCulture) ?? "";
                string caption = Convert.ToString(row["Benamning"], CultureInfo.InvariantCulture) ?? name;
                var item = new MenuItem { Header = caption };
                item.Click += (_, _) => AccessApp.OpenReport(name);
                menu.Items.Add(item);
            }
        }
        catch (Exception ex)
        {
            App.Log(ex);
        }
        return menu;
    }
}
