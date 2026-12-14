using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Bokforingsar")]
    public class Bokforingsar
    {
        [Key]
        [Column("Bokforingsar")]
        public string BokforingsarId { get; set; } = string.Empty;

        public string? Start { get; set; }
        public string? Slut { get; set; }
        public int? OmStangt { get; set; }
    }
}
