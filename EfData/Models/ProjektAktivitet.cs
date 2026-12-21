using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Table("ProjektAktivitet")]
    [PrimaryKey(nameof(Projektnummer), nameof(Aktivitetsnummer))]
    public partial class ProjektAktivitet
    {
        public int Projektnummer { get; set; }
        [ForeignKey(nameof(Projektnummer))]
        public Projekt? Projekt { get; set; }

        public int Aktivitetsnummer { get; set; }
        public int? Leverantorsnummer { get; set; }
        public string? StartFrom { get; set; }
        public string? TillOchMed { get; set; }
    }
}
