using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Table("LeverantorProjektAktivitet")]
    [PrimaryKey(nameof(Projektnummer), nameof(Aktivitetsnummer), nameof(Leverantorsnummer))]
    public partial class LeverantorProjektAktivitet
    {
        public int Projektnummer { get; set; }
        public int Aktivitetsnummer { get; set; }

        public int Leverantorsnummer { get; set; }
        [ForeignKey(nameof(Leverantorsnummer))]
        public Leverantor? Leverantor { get; set; }

        public string? StartFrom { get; set; }
        public string? TillOchMed { get; set; }
    }
}
