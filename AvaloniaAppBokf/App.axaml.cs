using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using EfData.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.IO;
using WpfAppBokf.Data;

namespace AvaloniaAppBokf;

public partial class App : Application
{
    public static void Log(Exception? exception)
    {
        if (exception != null)
        {
            System.Diagnostics.Trace.WriteLine(exception);
            try { File.AppendAllText(Path.Combine(Path.GetTempPath(), "AvaloniaAppBokf.log"), $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {exception}\n\n"); }
            catch { }
        }
    }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            string databasePath = Path.Combine(AppContext.BaseDirectory, "AdminDBProd.db");
            if (!File.Exists(databasePath))
            {
                File.Create(databasePath).Dispose();
                SqliteConnection connection = new($"Data Source={databasePath}");
                connection.Open();
                var options = new DbContextOptionsBuilder<AdministrationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                var dbContext = new AdministrationDbContext(options);
                dbContext.Database.EnsureCreated();

            }

            Db.Initialize(databasePath);
            var mainWindow = new MainWindow();
            WpfAppBokf.AccessApp.MainWindow = mainWindow;
            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
