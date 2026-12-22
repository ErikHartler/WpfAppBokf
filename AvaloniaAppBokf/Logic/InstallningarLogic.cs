using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

public sealed class InstallningarLogic : FormLogicBase
{
    public override void Loaded(AccessForm form)
    {
        if (form.RecordCursor == null) return;
        form.RecordCursor.Saved += (_, _) =>
        {
            Db.RefreshSetups();
            AccessApp.RefreshMainTitle();
        };
    }
}
