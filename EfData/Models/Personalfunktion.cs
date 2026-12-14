using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Personalfunktion")]
    public class Personalfunktion
    {
        [Key]
        [Column("Personalfunktion")]
        public string PersonalfunktionId { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }

        public ICollection<Personal> Personal { get; set; } = new List<Personal>();
        public ICollection<MenyvalPersFunkt> MenyvalBehorigheter { get; set; } = new List<MenyvalPersFunkt>();
    }
}
