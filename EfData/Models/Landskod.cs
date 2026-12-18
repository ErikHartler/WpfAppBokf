using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Landskod")]
    public partial class Landskod
    {
        [Key]
        [Column("Landskod")]
        public string Kod { get; set; } = string.Empty;

        public string? Land { get; set; }

        public ICollection<Leverantor> Leverantorer { get; set; } = [];
         
    }
}
