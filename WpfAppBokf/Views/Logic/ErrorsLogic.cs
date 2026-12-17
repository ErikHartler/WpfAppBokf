using System.Windows;
using WpfAppBokf.Controls;

namespace WpfAppBokf.Views.Logic;

public sealed class ErrorsLogic : FormLogicBase
{
    public override void Click(AccessForm form, ControlModel control)
    {
        if (FormViewBase.Normalize(control.Name) == "cmdok")
            Window.GetWindow(form)?.Close();
    }
}
