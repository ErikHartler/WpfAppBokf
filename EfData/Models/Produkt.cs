using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Produkt")]
    public partial class Produkt
    {
        [Key]
        public string ProduktTjanst { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }

        public string? Enhet { get; set; }
        [ForeignKey(nameof(Enhet))]
        public Enhet? EnhetNavigation { get; set; }

        public double? Enhetspris { get; set; }
    }
}
