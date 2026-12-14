using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Landskod")]
    public class Landskod
    {
        [Key]
        [Column("Landskod")]
        public string LandskodId { get; set; } = string.Empty;

        public string? Land { get; set; }

        public ICollection<Leverantor> Leverantorer { get; set; } = new List<Leverantor>();
    }
}
