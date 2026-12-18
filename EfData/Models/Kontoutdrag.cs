using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Kontoutdrag")]
    public partial class Kontoutdrag
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ID { get; set; }

        public string? Kundnummer { get; set; }
        public string? Frankontonummer { get; set; }
        public string? Landskod { get; set; }
        public DateTime ? Bokforingsdatum { get; set; }
        public string? Referens { get; set; }
        public DateTime? Transaktionsdatum { get; set; }
        public DateTime? Valuteringsdatum { get; set; }
        public string? Valuta { get; set; }
        public double? Belopp { get; set; }
        public string? TeckenBelopp { get; set; }
        public string? MottagandeKontonummer { get; set; }
        public string? UrsprungligValuta { get; set; }
        public double? UrsprungligtBelopp { get; set; }
        public string? EgenReferensID { get; set; }
        public string? EgenReferens { get; set; }
        public string? Transaktionskod { get; set; }
        public string? Handelsetext { get; set; }
        public string? Transaktionskodtext { get; set; }
        public string? Transaktionstext { get; set; }
        public string? Bankgironummer { get; set; }
        public double? Saldo { get; set; }
        public string? TeckenSaldo { get; set; }
    }
}
