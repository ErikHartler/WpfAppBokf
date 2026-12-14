using WpfAppBokf.Controls;

namespace WpfAppBokf.Views;

/// <summary>Maps a converted form name to its hand-written behaviour.</summary>
public static class FormLogicRegistry
{
    private static readonly Dictionary<string, Func<IFormLogic>> Factories = new(StringComparer.Ordinal)
    {
        [Key("frm_Faktura")] = static () => new Logic.FakturaLogic(),
        [Key("frm_sub_Fakturarader")] = static () => new Logic.FakturaRadLogic(),

        [Key("frm_Verifikation")] = static () => new Logic.VerifikationLogic(),
        [Key("frm_sub_Transaktion")] = static () => new Logic.TransaktionLogic(),
        [Key("frm_sub_MallTransaktioner")] = static () => new Logic.MallTransaktionLogic(),

        [Key("frm_Kund")] = static () => new Logic.KundLogic(),
        [Key("frm_sub_Kontaktperson")] = static () => new Logic.KontaktpersonLogic(),
        [Key("frm_Projekt")] = static () => new Logic.ProjektLogic(),

        [Key("frm_Faktura_ok_utskrift")] = static () => new Logic.FakturaUtskriftLogic(),
        [Key("frm_Menyval_pers")] = static () => new Logic.MenyvalPersLogic(),
        [Key("frm_valj_konto")] = static () => new Logic.ValjKontoLogic(),
        [Key("frm_valj_rapport")] = static () => new Logic.ValjRapportLogic(),
        [Key("frm_skriv_momsrapport")] = static () => new Logic.MomsrapportLogic(),
        [Key("frm_Inställningar")] = static () => new Logic.InstallningarLogic(),
        [Key("frmHuvudBok")] = static () => new Logic.HuvudBokLogic(),
        [Key("frm_startup")] = static () => new Logic.StartupLogic(),
        [Key("frm_Arsredovisning")] = static () => new Logic.ArsredovisningLogic(),
        [Key("frmErrors")] = static () => new Logic.ErrorsLogic(),
    };

    public static IFormLogic? For(string formName)
    {
        return Factories.TryGetValue(FormViewBase.Normalize(formName), out var factory)
            ? factory()
            : null;
    }

    private static string Key(string name) => FormViewBase.Normalize(name);
}
