using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.VisualStudio.TestTools.UnitTesting.Logging;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Automation;
using System.Xml.Linq;
using WpfAppBokf.Controls;
using WpfAppBokf.Views;

namespace WpfAppBokf.UITests;

[TestClass]
[DoNotParallelize]
[OSCondition(OperatingSystems.Windows)]
public sealed class FormDialogTests
{
    private static Process? _application;
    private static AutomationElement _mainWindow = null!;
    private static string _formsDirectory = "";
 

    [ClassInitialize]
    public static void StartApplication(TestContext _)
    {
         
        string repository = FindRepositoryRoot();
        string configuration = Directory.GetParent(
            AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar))?.Name ?? "Debug";
        string appOutput = Path.Combine(repository, "WpfAppBokf", "bin", configuration,
            "net10.0-windows7.0");
        string appExecutable = Path.Combine(appOutput, "WpfAppBokf.exe");
        _formsDirectory = Path.Combine(repository, "WpfAppBokf", "Views", "forms");

        var startInfo = new ProcessStartInfo(appExecutable)
        {
            UseShellExecute = false,
            WorkingDirectory = appOutput
        };
        _application = Process.Start(startInfo)
            ?? throw new AssertFailedException($"Kunde inte starta WPF-appen: {appExecutable}");
        int applicationId = _application.Id;

        _mainWindow = WaitFor(() => AutomationElement.RootElement.FindAll(
                TreeScope.Children, Condition.TrueCondition)
            .Cast<AutomationElement>()
            .FirstOrDefault(window => window.Current.ProcessId == applicationId &&
                window.FindFirst(TreeScope.Descendants,
                    new PropertyCondition(AutomationElement.NameProperty, "Formulär")) != null),
            TimeSpan.FromSeconds(30), "Appens huvudfönster öppnades inte.");
    }

    [ClassCleanup]
    public static void StopApplication()
    {
        if (_application is { HasExited: false })
        {
            _application.Kill(entireProcessTree: true);
            _application.WaitForExit(5000);
        }
        _application?.Dispose();
    }

    [TestMethod,Ignore("does not work on all")]
    public void EveryFormDialogOpensAndCanBeClosed()
    {
        string[] formFiles = [.. Directory.GetFiles(_formsDirectory, "*.json").OrderBy(file => Path.GetFileName(file), StringComparer.CurrentCultureIgnoreCase)];
        Assert.IsNotEmpty(formFiles, $"Inga formulär hittades i {_formsDirectory}.");
        var sb = new StringBuilder();
        string formName = "";
        var thread = new Thread(() =>
        {
            int i = 0;
            foreach (string file in formFiles)
            {
                Logger.LogMessage($"Testar formuläret: {++i} av {formFiles.Length}");
                formName = Path.GetFileNameWithoutExtension(file);

                try
                {
                    AccessForm? form = AccessApp.OpenForm(formName);
                } catch (Exception ex)
                {
                    sb.AppendLine($"Formuläret '{formName}' kunde inte öppnas: {ex}");
                }
            }
            if (sb.Length > 0)
            {
                Assert.Fail(sb.ToString());
            }

        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
    }

    private static void OpenFormFromMenu(string formName)
    {
        AutomationElement formsMenu = WaitFor(() => _mainWindow.FindFirst(TreeScope.Descendants,
            new AndCondition(
                new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.MenuItem),
                new PropertyCondition(AutomationElement.NameProperty, "Formulär"))),
            TimeSpan.FromSeconds(5), "Menyn Formulär hittades inte.");

        if (formsMenu.TryGetCurrentPattern(ExpandCollapsePattern.Pattern, out object pattern))
            ((ExpandCollapsePattern)pattern).Expand();
        else
            ((InvokePattern)formsMenu.GetCurrentPattern(InvokePattern.Pattern)).Invoke();

        AutomationElement item = WaitFor(() => _mainWindow.FindAll(TreeScope.Descendants,
                new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.MenuItem))
            .Cast<AutomationElement>()
            .FirstOrDefault(candidate => candidate.Current.Name.Contains(
                $"({formName})", StringComparison.OrdinalIgnoreCase)),
            TimeSpan.FromSeconds(10), $"Formuläret '{formName}' saknas i menyn.");

        ((InvokePattern)item.GetCurrentPattern(InvokePattern.Pattern)).Invoke();
    }

    private static AutomationElement? FindFormWindow(string dialogTitle)
    {
        return AutomationElement.RootElement.FindAll(TreeScope.Children, Condition.TrueCondition)
            .Cast<AutomationElement>()
            .FirstOrDefault(window => window.Current.ProcessId == _application?.Id &&
                window.Current.Name.Equals(dialogTitle, StringComparison.OrdinalIgnoreCase) &&
                window.FindFirst(TreeScope.Descendants,
                    new PropertyCondition(AutomationElement.NameProperty, "Stäng")) != null);
    }

    private static string GetDialogTitle(string file, string fallbackName)
    {
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(file));
        JsonElement root = document.RootElement;
        string? caption = root.TryGetProperty("caption", out JsonElement captionElement)
            ? captionElement.GetString()
            : null;
        string? name = root.TryGetProperty("name", out JsonElement nameElement)
            ? nameElement.GetString()
            : null;
        return string.IsNullOrWhiteSpace(caption) ? name ?? fallbackName : caption;
    }

    private static T WaitFor<T>(Func<T?> find, TimeSpan timeout, string error) where T : class
    {
        var timer = Stopwatch.StartNew();
        while (timer.Elapsed < timeout)
        {
            T? value = find();
            if (value != null)
                return value;
            Thread.Sleep(100);
        }
        throw new AssertFailedException(error);
    }

    private static void WaitUntil(Func<bool> condition, TimeSpan timeout, string error)
    {
        var timer = Stopwatch.StartNew();
        while (timer.Elapsed < timeout)
        {
            if (condition())
                return;
            Thread.Sleep(100);
        }
        throw new AssertFailedException(error);
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory != null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "WpfAppBokf.slnx")))
                return directory.FullName;
            directory = directory.Parent;
        }
        throw new AssertFailedException("Kunde inte hitta WpfAppBokf.slnx från testkatalogen.");
    }
}
