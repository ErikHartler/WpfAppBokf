using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("LevFaktura")]
    public class LevFaktura
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LevFakturanummer { get; set; }

        public string? Fakturadatum { get; set; }
        public string? Forfallodatum { get; set; }
        public string? Utskriftsdatum { get; set; }

        public int? Leverantorsnummer { get; set; }
        [ForeignKey(nameof(Leverantorsnummer))]
        public Leverantor? Leverantor { get; set; }

        public double? BeloppExklMoms { get; set; }
        public double? MomsKr { get; set; }
        public double? BeloppInklMomsKr { get; set; }
        public double? BetaltKr { get; set; }
        public string? Betaldatum { get; set; }
        public string? VarReferens { get; set; }
        public string? ErRefForN { get; set; }
        public string? Kommentar { get; set; }
        public string? ErRefEfterN { get; set; }
        public string? Villkor { get; set; }
        public double? Momssats { get; set; }
        public int? VerNr { get; set; }
        public int? Godkann { get; set; }

        public ICollection<LevFakturaRad> Rader { get; set; } = new List<LevFakturaRad>();
    }
}
