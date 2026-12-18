using System.Text.Json;
using System.Text.Json.Serialization;
using WpfAppBokf.Views;

namespace AvaloniaAppBokf.Forms;

internal static class FormStore
{
    private static readonly Dictionary<string, string> Paths = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, FormModel> Cache = new(StringComparer.Ordinal);
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    private static void Index()
    {
        if (Paths.Count != 0)
            return;
        string folder = Path.Combine(AppContext.BaseDirectory, "Views", "forms");
        if (!Directory.Exists(folder))
            return;
        foreach (string file in Directory.GetFiles(folder, "*.json"))
            Paths[WpfAppBokf.Controls.FormViewBase.Normalize(Path.GetFileNameWithoutExtension(file))] = file;
    }

    public static IEnumerable<string> Names
    {
        get { Index(); return Paths.Values.Select(Path.GetFileNameWithoutExtension).Where(name => name != null)!; }
    }

    public static FormModel? Load(string name)
    {
        Index();
        if (!Paths.TryGetValue(WpfAppBokf.Controls.FormViewBase.Normalize(name), out string? path))
            return null;
        if (Cache.TryGetValue(path, out FormModel? cached))
            return cached;
        try
        {
            FormModel? model = JsonSerializer.Deserialize<FormModel>(File.ReadAllText(path), Options);
            if (model != null)
                Cache[path] = model;
            return model;
        }
        catch (Exception ex)
        {
            AvaloniaAppBokf.App.Log(ex);
            return null;
        }
    }
}
