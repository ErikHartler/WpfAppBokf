using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Projekt")]
    public class Projekt
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Projektnr { get; set; }

        public int? Kundnr { get; set; }
        [ForeignKey(nameof(Kundnr))]
        public Kund? Kund { get; set; }

        public string? StartFrom { get; set; }
        public string? Kod { get; set; }
        public string? Beskrivning { get; set; }

        public string? Projektledare { get; set; }
        [ForeignKey(nameof(Projektledare))]
        public Personal? ProjektledareNavigation { get; set; }

        public string? TillOchMed { get; set; }
        public double? Timpris { get; set; }
        public string? VarReferens { get; set; }
        public string? ErReferens { get; set; }

        public ICollection<ProjektAktivitet> Aktiviteter { get; set; } = new List<ProjektAktivitet>();
    }
}
