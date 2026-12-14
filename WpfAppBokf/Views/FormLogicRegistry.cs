using WpfAppBokf.Controls;

namespace WpfAppBokf.Views;

/// <summary>Maps a converted form name to its hand-written behaviour.</summary>
public static class FormLogicRegistry
{
    private static readonly Dictionary<string, Func<IFormLogic>> Factories = new(StringComparer.Ordinal)
    {
        [Key("frm_Faktura")] = () => new Logic.FakturaLogic(),
        [Key("frm_sub_Fakturarader")] = () => new Logic.FakturaRadLogic(),

        [Key("frm_Verifikation")] = () => new Logic.VerifikationLogic(),
        [Key("frm_sub_Transaktion")] = () => new Logic.TransaktionLogic(),
        [Key("frm_sub_MallTransaktioner")] = () => new Logic.MallTransaktionLogic(),

        [Key("frm_Kund")] = () => new Logic.KundLogic(),
        [Key("frm_sub_Kontaktperson")] = () => new Logic.KontaktpersonLogic(),
        [Key("frm_Projekt")] = () => new Logic.ProjektLogic(),

        [Key("frm_Faktura_ok_utskrift")] = () => new Logic.FakturaUtskriftLogic(),
        [Key("frm_Menyval_pers")] = () => new Logic.MenyvalPersLogic(),
        [Key("frm_valj_konto")] = () => new Logic.ValjKontoLogic(),
        [Key("frm_valj_rapport")] = () => new Logic.ValjRapportLogic(),
        [Key("frm_skriv_momsrapport")] = () => new Logic.MomsrapportLogic(),
        [Key("frm_Inställningar")] = () => new Logic.InstallningarLogic(),
        [Key("frmHuvudBok")] = () => new Logic.HuvudBokLogic(),
        [Key("frm_startup")] = () => new Logic.StartupLogic(),
        [Key("frm_Arsredovisning")] = () => new Logic.ArsredovisningLogic(),
        [Key("frmErrors")] = () => new Logic.ErrorsLogic(),
    };

    public static IFormLogic? For(string formName)
    {
        return Factories.TryGetValue(FormViewBase.Normalize(formName), out var factory)
            ? factory()
            : null;
    }

    private static string Key(string name) => FormViewBase.Normalize(name);
}
