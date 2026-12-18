using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Bokföringsar")]
    public partial class Bokforingsar
    {
        [Key]
        [Column("Bokföringsår")]
        public string BokforingsarId { get; set; } = string.Empty;

        public DateTime? Start { get; set; }
        public DateTime? Slut { get; set; }
        public bool? OmStangt { get; set; }
    }
}
