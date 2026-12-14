using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Rapport")]
    public class Rapport
    {
        [Key]
        [Column("Rapport")]
        public string RapportId { get; set; } = string.Empty;

        public string? Benamning { get; set; }
        public int? OmTeckenvandning { get; set; }
        public int? OmKol2IB { get; set; }
        public string? Kommentar { get; set; }

        public ICollection<RapportRad> Rader { get; set; } = new List<RapportRad>();
    }
}
