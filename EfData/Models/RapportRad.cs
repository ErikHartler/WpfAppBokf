using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Table("RapportRad")]
    [PrimaryKey(nameof(Rapport), nameof(Radnr))]
    public partial class RapportRad
    {
        public string Rapport { get; set; } = string.Empty;
        [ForeignKey(nameof(Rapport))]
        public Rapport? RapportNavigation { get; set; }

        public int Radnr { get; set; }
        public string? KontoFrom { get; set; }
        public string? KontoTom { get; set; }
        public string? RadFromTom { get; set; }
        public string? Radbenamning { get; set; }
        public int? OmAdderaIB { get; set; }
    }
}
