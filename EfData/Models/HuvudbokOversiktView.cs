using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Keyless]
    public partial class HuvudbokOversiktView
    {
        public int Verifikation { get; set; }
        public string? Bokforingsdatum { get; set; }
        public string? Transaktionsdatum { get; set; }
        public string? VerifikationBeskrivning { get; set; }
        public int Radnummer { get; set; }
        public string? Konto { get; set; }
        public string? KontoBenamning { get; set; }
        public string? Arsredovisningsrad { get; set; }
        public string? Kostnadsstalle { get; set; }
        public string? KostnadsstalleBeskrivning { get; set; }
        public double DebetKr { get; set; }
        public double KreditKr { get; set; }
        public double NettoKr { get; set; }
        public int? Kundnummer { get; set; }
        public int? Fakturanr { get; set; }
    }
}
