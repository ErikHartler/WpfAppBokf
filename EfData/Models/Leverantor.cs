using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Leverantor")]
    public class Leverantor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Leverantorsnummer { get; set; }

        public string? Namn { get; set; }
        public string? Adress { get; set; }
        public string? Postnummer { get; set; }
        public string? Ort { get; set; }

        public string? Land { get; set; }
        [ForeignKey(nameof(Land))]
        public Landskod? Landskod { get; set; }

        public string? Telefonnummer { get; set; }
        public string? Telefax { get; set; }

        public ICollection<KontaktpersonLeverantor> Kontaktpersoner { get; set; } = new List<KontaktpersonLeverantor>();
        public ICollection<LevFaktura> Leverantorsfakturor { get; set; } = new List<LevFaktura>();
        public ICollection<LeverantorProjektAktivitet> ProjektAktiviteter { get; set; } = new List<LeverantorProjektAktivitet>();
    }
}
