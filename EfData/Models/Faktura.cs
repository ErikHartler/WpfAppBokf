using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Faktura")]
    public partial class Faktura
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Fakturanummer { get; set; }

        public DateTime? Fakturadatum { get; set; }
        public DateTime? Forfallodatum { get; set; }
        public DateTime? Utskriftsdatum { get; set; }

        public int? Kundnummer { get; set; }
        

        public string? Kundnamn { get; set; }
        public string? Box { get; set; }
        public string? Postnummer { get; set; }
        public string? Ort { get; set; }
        public double? BeloppExklMoms { get; set; }
        public double? MomsKr { get; set; }
        public double? BeloppInklMomsKr { get; set; }
        public double? BetaltKr { get; set; }
        public DateTime? Betaldatum { get; set; }
        public string? VarReferens { get; set; }
        public string? ErRefForN { get; set; }
        public string? Kommentar { get; set; }
        public string? ErRefEfterN { get; set; }
        public string? Villkor { get; set; }
        public double? Momssats { get; set; }
        public int? VerNr { get; set; }
        public string? Paminnelse1 { get; set; }
        public string? Paminnelse2 { get; set; }
        public string? Inkasso { get; set; }
        public double? UtestaendeFordr { get; set; }
        public string? COAdress { get; set; }
        public string? Land { get; set; }
        public int? Godkann { get; set; }
        public string? Projekt { get; set; }

        [ForeignKey(nameof(Kundnummer))]
        public virtual Kund? KundNavigation { get; set; }
      
        public ICollection<Fakturarad> Rader { get; set; } = [];
    }
}
