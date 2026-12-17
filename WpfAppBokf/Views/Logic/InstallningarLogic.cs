using System.Windows;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

/// <summary>Reloads the settings snapshot whenever the Installningar row is saved.</summary>
public sealed class InstallningarLogic : FormLogicBase
{
    public override void Loaded(AccessForm form)
    {
        form.RecordCursor?.Saved += static (_, _) =>
            {
                Db.RefreshSetups();
                if (Application.Current?.MainWindow is { } window)
                    window.Title = Db.Setups.Title;
            };
    }
}
