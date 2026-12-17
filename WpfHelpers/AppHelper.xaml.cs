
using System.IO;
using System.Windows;
using System.Windows.Threading;
using WpfHelpers.Data;

namespace WpfHelpers;

public abstract partial class AppHelper  : Application  
{
    private static readonly Lock LogLock = new();
    protected string filename { get; set; } = "AdminDBProd.db";
    protected abstract bool CreateDb();     
    protected bool CreateDbFile(string filename)  
    {
        bool returnvalue = false;
        try
        {
            string dbPath = Path.Combine(AppContext.BaseDirectory, filename);
            if (!File.Exists(dbPath))
            {
                File.Create(dbPath).Dispose();
                returnvalue= CreateDb();

            }
            Db.Initialize(dbPath);
        }
        catch (Exception ex)
        {
            Log(ex);
            MessageBox.Show($"Kunde inte öppna databasen.\n\n{ex.Message}", "Administration",
                MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
            returnvalue=false;
        }
        return returnvalue;
    }
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += static (_, args) => Log(args.ExceptionObject as Exception);
        CreateDbFile(filename);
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
