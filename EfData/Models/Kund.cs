using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Kund")]
    public class Kund
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Kundnummer { get; set; }

        public string? Kundnamn { get; set; }
        public string? Box { get; set; }
        public string? Postnummer { get; set; }
        public string? Ort { get; set; }
        public string? KontPersFornamn { get; set; }
        public string? KontPersEfternamn { get; set; }
        public int? Forfallodagar { get; set; }
        public string? Telefon { get; set; }
        public string? Telefax { get; set; }
        public string? Kommentar { get; set; }
        public string? Villkor { get; set; }
        public double? IBKredit { get; set; }

        public ICollection<Faktura> Fakturor { get; set; } = new List<Faktura>();
        public ICollection<KontaktpersonKund> Kontaktpersoner { get; set; } = new List<KontaktpersonKund>();
        public ICollection<Projekt> Projekt { get; set; } = new List<Projekt>();
    }
}
