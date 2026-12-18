using WpfAppBokf.Controls;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

/// <summary>Ported behaviour of frm_startup.</summary>
public sealed class StartupLogic : FormLogicBase
{
    public override void Loaded(AccessForm form)
    {
        if (!string.IsNullOrWhiteSpace(Db.Setups.Company))
            form.SetCaption($"{form.FormCaption} {Db.Setups.Company}");
    }

    public override void Click(AccessForm form, ControlModel control)
    {
        switch (FormViewBase.Normalize(control.Name))
        {
            case "cmdfaktura": AccessApp.OpenForm("frm_Faktura"); break;
            case "cmdfakturautskrift": AccessApp.OpenForm("frm_Fakturautskrift"); break;
            case "cmdpersonal": AccessApp.OpenForm("frm_Personal"); break;
            case "cmdmeny": AccessApp.OpenForm("frm_Menyval"); break;
            case "cmdmenypersFunkt": AccessApp.OpenForm("frm_MenyPersFunkt"); break;
            case "cmdmenyeranvändare": AccessApp.OpenForm("frm_MenyerAnvändare"); break;
            case "cmdkostnadsbärare": AccessApp.OpenForm("frm_Kostnadsbärare"); break;
            case "cmdbokfar": AccessApp.OpenForm("frm_Bokföringsår"); break;
            case "cmdhuvudboköversikt": AccessApp.OpenReport("rpt_Huvudboköversikt"); break;
            case "cmdleverantörsfakturor": AccessApp.OpenReport("rpt_Leverantörsfakturor"); break;




            case "cmdinstallningar": AccessApp.OpenForm("frm_Inställningar"); break;
            case "cmdkalkylatorn": AccessApp.RunShell("calc.exe"); break;
            case "cmdkund": AccessApp.OpenForm("frm_Kund"); break;
            case "cmdver": AccessApp.OpenForm("frm_Verifikation"); break;
            case "cmdhuvudbok": AccessApp.OpenReport("rpt_Huvudbok"); break;
            case "cmdreport": AccessApp.OpenReport("rpt_Dagbok"); break;
            case "cmdreprad": AccessApp.OpenForm("frm_valj_rapport"); break;
            case "cmdmomsrapport": AccessApp.OpenForm("frm_skriv_momsrapport"); break;
            case "cmdkundreskontra": AccessApp.OpenReport("rpt_Kundreskontra"); break;
             
            case "cmdenhet": AccessApp.OpenForm("frm_Enhet"); break;
            case "cmdkonto": AccessApp.OpenForm("frm_Konto"); break;
            case "cmdprodukt": AccessApp.OpenForm("frm_Produkt"); break;
            case "cmdrapport": AccessApp.OpenForm("frm_Rapport"); break;
            case "cmdmallver": AccessApp.OpenForm("frm_MallVerifikat"); break;            
            case "cmdmoms": AccessApp.OpenForm("frm_momsperioder"); break;
        }
    }
}
