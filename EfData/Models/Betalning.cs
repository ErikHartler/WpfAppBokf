using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Table("Betalning")]
    [PrimaryKey(nameof(Transdatum), nameof(Betalsatt), nameof(Gironr))]
    public partial class Betalning
    {
        public DateTime Transdatum { get; set; } 
        public string Betalsatt { get; set; } = string.Empty;
        public int Gironr { get; set; }
        public double? Inbetalning { get; set; }
        public double? Utbetalning { get; set; }
        public int? Kundnr { get; set; }
        public int? Kundfakturanr { get; set; }
        public int? Leverantorsnr { get; set; }
        public int? Levfakturanr { get; set; }
        public DateTime? Registreringsdatum { get; set; }
        public string? RegistreradAv { get; set; }
    }
}
