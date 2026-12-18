using System.Data;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using WpfAppBokf.Controls;
using WpfAppBokf.Data;
using WpfAppBokf;
using AvaloniaAppBokf.Forms;

namespace AvaloniaAppBokf;

public partial class MainWindow : Window
{
    private readonly string _user = Db.CurrentUser;

    public MainWindow()
    {
        InitializeComponent();
        BuildMenu();
        BuildQuickButtons();
        UpdateHeader();
        Db.DatabaseChanged += (_, _) => UpdateHeader();
        Activated += (_, _) => UpdateHeader();
    }

    private void UpdateHeader()
    {
        Title = Db.Setups.Title;
        StatusCompany.Text = CompanyTitle.Text = Db.Setups.Company;
        StatusUser.Text = $"Användare: {_user}";
        StatusDatabase.Text = Db.DatabasePath;
        CompanyInfo.Text = $"Organisationsnummer {Db.Setups.OrgNumber}   ·   Bokföringsår {Db.Setups.From:yyyy}-{Db.Setups.To:yyyy}";
    }

    private void BuildQuickButtons()
    {
        AddQuickButton("Fakturaregistrering", "frm_Faktura");
        AddQuickButton("Kundregister", "frm_Kund");
        AddQuickButton("Verifikationer", "frm_Verifikation");
        AddQuickButton("Leverantörer", "frm_Leverantor");
        AddQuickButton("Leverantörsfakturor", "frm_LevFaktura");
        AddQuickButton("Projekt", "frm_Projekt");
        AddQuickButton("Huvudbok", "frmHuvudBok");
        AddQuickButton("Inställningar", "frm_Inställningar");
        var import = new Button { Content = "Importera från Access", Width = 185, Height = 42, Margin = new Thickness(0, 0, 10, 10), HorizontalContentAlignment = HorizontalAlignment.Left, Padding = new Thickness(10, 0) };
        import.Click += (_, _) => ImportAccessDatabase();
        QuickButtons.Children.Add(import);
    }

    private static void ImportAccessDatabase()
    {
        const string source = @"C:\erikAdm\bokföring\AB2026\AdminDBProd.mdb";
        if (!FormViewBase.Confirm($"Importera poster från:\n{source}\n\ntill:\n{Db.DatabasePath}\n\nBefintliga poster i tabeller som finns i båda databaserna ersätts. Vill du fortsätta?")) return;
        try
        {
            var result = WpfAppBokf.Data.AccessDatabaseImporter.Import(source, Db.Connection);
            Db.RefreshSetups();
            FormViewBase.Info($"Importen är klar. {result.Records} poster importerades från {result.Tables} tabeller.");
        }
        catch (Exception ex) { App.Log(ex); FormViewBase.Warn($"Importen misslyckades. Databasändringarna har återställts.\n\n{ex.Message}"); }
    }

    private void AddQuickButton(string text, string form)
    {
        var button = new Button
        {
            Content = text, Width = 185, Height = 42, Margin = new Thickness(0, 0, 10, 10),
            HorizontalContentAlignment = HorizontalAlignment.Left, Padding = new Thickness(10, 0)
        };
        button.Click += (_, _) => AccessApp.OpenForm(form);
        QuickButtons.Children.Add(button);
    }

    private void BuildMenu()
    {
        try
        {
            DataTable rows = Db.Connection.Query(
                "SELECT M.Meny, M.Beskrivning AS MenyBeskrivning, V.Menyvalsnr, V.Menyval, V.Form, V.Report, V.Query, V.ShellFunction " +
                "FROM Meny M JOIN Menyval V ON V.Meny=M.Meny JOIN Menyval_Person P ON P.Menyvalsnummer=V.Menyvalsnr " +
                "WHERE P.MakeCmd=1 AND lower(P.Anvandare)=lower(@u) ORDER BY M.Presentationsordning,V.Menyval", _user);
            foreach (var group in rows.Rows.Cast<DataRow>().GroupBy(r => Convert.ToString(r["Meny"], CultureInfo.InvariantCulture) ?? ""))
            {
                var menu = new MenuItem { Header = Convert.ToString(group.First()["MenyBeskrivning"], CultureInfo.InvariantCulture) is { Length: > 0 } label ? label : group.Key };
                foreach (DataRow row in group) menu.Items.Add(BuildMenuItem(row));
                MainMenu.Items.Add(menu);
            }
        }
        catch (Exception ex) { App.Log(ex); }

        MainMenu.Items.Add(new Separator());
        MainMenu.Items.Add(BuildFormsMenu());
        MainMenu.Items.Add(BuildObjectMenu("Frågor", "view"));
        MainMenu.Items.Add(BuildReportMenu());
    }

    private static MenuItem BuildFormsMenu()
    {
        var menu = new MenuItem { Header = "Formulär" };
        foreach (string name in FormStore.Names.OrderBy(name => name, StringComparer.CurrentCultureIgnoreCase))
        {
            var item = new MenuItem { Header = name };
            item.Click += (_, _) => AccessApp.OpenForm(name);
            menu.Items.Add(item);
        }
        return menu;
    }

    private static MenuItem BuildMenuItem(DataRow row)
    {
        var item = new MenuItem { Header = Convert.ToString(row["Menyval"], CultureInfo.InvariantCulture) ?? "" };
        string form = Convert.ToString(row["Form"], CultureInfo.InvariantCulture) ?? "";
        string report = Convert.ToString(row["Report"], CultureInfo.InvariantCulture) ?? "";
        string query = Convert.ToString(row["Query"], CultureInfo.InvariantCulture) ?? "";
        string shell = Convert.ToString(row["ShellFunction"], CultureInfo.InvariantCulture) ?? "";
        long number = Convert.ToInt64(row["Menyvalsnr"], CultureInfo.InvariantCulture);
        item.Click += (_, _) =>
        {
            if (form.Length > 0) AccessApp.OpenForm(form);
            else if (report.Length > 0) AccessApp.OpenReport(report);
            else if (query.Length > 0) AccessApp.OpenQuery(query);
            else if (shell.Length > 0) AccessApp.RunShell(shell);
            try { Db.Connection.Execute("UPDATE Menyval_Person SET AnvandAntal=COALESCE(AnvandAntal,0)+1,AnvandSenast=@now WHERE Menyvalsnummer=@n AND lower(Anvandare)=lower(@u)", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), number, Db.CurrentUser); }
            catch (Exception ex) { App.Log(ex); }
        };
        return item;
    }

    private static MenuItem BuildObjectMenu(string title, string type)
    {
        var menu = new MenuItem { Header = title };
        try
        {
            string query = "SELECT name FROM sqlite_master WHERE type='view' AND name NOT LIKE 'sqlite_%' ORDER BY name";
            foreach (DataRow row in Db.Connection.Query(query).Rows)
            {
                string name = Convert.ToString(row["name"], CultureInfo.InvariantCulture) ?? "";
                var item = new MenuItem { Header = name };
                item.Click += (_, _) => { if (type == "form") AccessApp.OpenForm(name); else AccessApp.OpenQuery(name); };
                menu.Items.Add(item);
            }
        }
        catch (Exception ex) { App.Log(ex); }
        return menu;
    }

    private static MenuItem BuildReportMenu()
    {
        var menu = new MenuItem { Header = "Rapporter" };
        try
        {
            foreach (DataRow row in Db.Connection.Query("SELECT Rapport,Benamning FROM Rapport ORDER BY Rapport").Rows)
            {
                string name = Convert.ToString(row["Rapport"], CultureInfo.InvariantCulture) ?? "";
                string label = Convert.ToString(row["Benamning"], CultureInfo.InvariantCulture) ?? name;
                var item = new MenuItem { Header = label };
                item.Click += (_, _) => AccessApp.OpenReport(name);
                menu.Items.Add(item);
            }
        }
        catch (Exception ex) { App.Log(ex); }
        return menu;
    }
}
