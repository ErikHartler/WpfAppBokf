using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Kostnadsstalle")]
    public partial class Kostnadsstalle
    {
        [Key]
        [Column("Kostnadsstalle")]
        public string KostnadsstalleId { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }

        public ICollection<Transaktion> Transaktioner { get; set; } = [];
    }
}
