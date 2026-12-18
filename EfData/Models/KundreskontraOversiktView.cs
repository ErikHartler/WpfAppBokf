using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    // =========================================================================
    // 2. KEYLESS VIEW ENTITIES (Saved Access Queries & Lookup Views)
    // =========================================================================

    [Keyless]
    public partial class KundreskontraOversiktView
    {
        public int Fakturanummer { get; set; }
        public string? Fakturadatum { get; set; }
        public string? Forfallodatum { get; set; }
        public int? Kundnummer { get; set; }
        public string? Kundnamn { get; set; }
        public double? BeloppExklMoms { get; set; }
        public double? MomsKr { get; set; }
        public double? BeloppInklMomsKr { get; set; }
        public double BetaltKr { get; set; }
        public string? Betaldatum { get; set; }
        public double UtestaendeFordr { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? VerNr { get; set; }
        public string? Projekt { get; set; }
    }
}
