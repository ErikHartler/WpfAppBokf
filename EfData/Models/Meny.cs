using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Meny")]
    public class Meny
    {
        [Key]
        [Column("Meny")]
        public string MenyId { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }
        public int? Presentationsordning { get; set; }

        public ICollection<Menyval> Menyval { get; set; } = new List<Menyval>();
    }
}
