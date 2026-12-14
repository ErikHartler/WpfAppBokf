using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Menyval")]
    public class Menyval
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Menyvalsnr { get; set; }

        [Column("Menyval")]
        public string? MenyvalNamn { get; set; }

        public string? Meny { get; set; }
        [ForeignKey(nameof(Meny))]
        public Meny? MenyNavigation { get; set; }

        public string? Beskrivning { get; set; }
        public string? Form { get; set; }
        public string? Report { get; set; }
        public string? Query { get; set; }
        public string? ShellFunction { get; set; }

        public ICollection<MenyvalPerson> AnvandarBehorigheter { get; set; } = new List<MenyvalPerson>();
    }
}
