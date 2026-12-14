using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Kostnadsbarare")]
    public class Kostnadsbarare
    {
        [Key]
        [Column("Kostnadsbarare")]
        public string KostnadsbarareId { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }

        public ICollection<Transaktion> Transaktioner { get; set; } = new List<Transaktion>();
    }
}
