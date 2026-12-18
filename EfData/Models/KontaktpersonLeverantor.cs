using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Table("Kontaktperson_Leverantor")]
    [PrimaryKey(nameof(Leverantorsnummer), nameof(Radnummer))]
    public partial class KontaktpersonLeverantor
    {
        public int Leverantorsnummer { get; set; }
        [ForeignKey(nameof(Leverantorsnummer))]
        public Leverantor? Leverantor { get; set; }

        public int Radnummer { get; set; }
        public string? Fornamn { get; set; }
        public string? Efternamn { get; set; }
        public string? TelefonDirekt { get; set; }
        public string? TelefonHem { get; set; }
        public string? TelefonMobil { get; set; }
    }
}
