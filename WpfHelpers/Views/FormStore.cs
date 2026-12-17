using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using WpfHelpers.Controls;

namespace WpfHelpers.Views;

/// <summary>Loads the generated form models from disk (copied to the output directory).</summary>
public static class FormStore
{
    private static readonly Dictionary<string, FormModel> Cache = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, string> Paths = new(StringComparer.Ordinal);

    private static string Folder => Path.Combine(AppContext.BaseDirectory, "Views", "forms");

    private static void EnsureIndex()
    {
        if (Paths.Count > 0)
            return;
        if (!Directory.Exists(Folder))
            return;
        foreach (string file in Directory.GetFiles(Folder, "*.json"))
        {
            string name = Path.GetFileNameWithoutExtension(file);
            Paths[FormViewBase.Normalize(name)] = file;
        }
    }

    public static IEnumerable<string> Names
    {
        get
        {
            EnsureIndex();
            return Paths.Keys;
        }
    }

    public static FormModel? Load(string name)
    {
        EnsureIndex();
        if (!Paths.TryGetValue(FormViewBase.Normalize(name), out string? path))
            return null;
        if (Cache.TryGetValue(path, out var cached))
            return cached;
        try
        {
            string json = File.ReadAllText(path);
            var model = JsonSerializer.Deserialize<FormModel>(json, Options);
            if (model == null)
                return null;
            Cache[path] = model;
            return model;
        }
        catch (Exception ex)
        {
            AppHelper.Log(ex);
            return null;
        }
    }

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };
}
