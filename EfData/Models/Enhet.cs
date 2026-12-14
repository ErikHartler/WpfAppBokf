using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Enhet")]
    public class Enhet
    {
        [Key]
        [Column("Enhet")]
        public string EnhetId { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }

        public ICollection<Fakturarad> Fakturarader { get; set; } = new List<Fakturarad>();
        public ICollection<Produkt> Produkter { get; set; } = new List<Produkt>();
    }
}
