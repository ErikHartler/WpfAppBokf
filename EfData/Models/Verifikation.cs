using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Verifikation")]
    public class Verifikation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("Verifikation")]
        public int VerifikationNr { get; set; }

        public string? Beskrivning { get; set; }
        public string? Transaktionsdatum { get; set; }
        public double? DebetKr { get; set; }
        public double? KreditKr { get; set; }
        public string? Bokforingsdatum { get; set; }
        public int? Kundnummer { get; set; }
        public int? Fakturanr { get; set; }

        public ICollection<Transaktion> Transaktioner { get; set; } = new List<Transaktion>();
    }
}
