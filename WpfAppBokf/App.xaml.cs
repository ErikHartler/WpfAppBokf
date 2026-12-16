using EfData.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using WpfAppBokf.Data;

namespace WpfAppBokf;

public partial class App : Application
{
    private static readonly Lock LogLock = new();
    
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += static (_, args) => Log(args.ExceptionObject as Exception);

        try
        {
            string dbPath = Path.Combine(AppContext.BaseDirectory, "AdminDBProd.db");
            if (!File.Exists(dbPath))
            {
                File.Create(dbPath).Dispose();
                SqliteConnection connection = new($"Data Source={dbPath}");
                connection.Open();
                var options = new DbContextOptionsBuilder<AdministrationDbContext>()
                    .UseSqlite(connection)
                    .Options;
                 
                var dbContext = new AdministrationDbContext(options);
                dbContext.Database.EnsureCreated();
                
                //MessageBox.Show($"Databasen hittades inte:\n{dbPath}", "Administration",
                //    MessageBoxButton.OK, MessageBoxImage.Error);
                //Shutdown(1);
                //return;
            }
            Db.Initialize(dbPath);
        }
        catch (Exception ex)
        {
            Log(ex);
            MessageBox.Show($"Kunde inte öppna databasen.\n\n{ex.Message}", "Administration",
                MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        var window = new MainWindow();
        MainWindow = window;
        AccessApp.MainWindow = window;
        window.Show();
    }

    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Log(e.Exception);
        MessageBox.Show($"Ett oväntat fel inträffade:\n\n{e.Exception.Message}", "Administration",
            MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }

    public static void Log(Exception? ex)
    {
        if (ex == null)
            return;
        try
        {
            string path = Path.Combine(Path.GetTempPath(), "WpfAppBokf.log");
            lock (LogLock)
                File.AppendAllText(path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {ex}\n\n");
        }
        catch
        {
            // Logging must never fail the application.
        }
    }
}
