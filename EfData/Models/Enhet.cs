using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Enhet")]
    public partial class Enhet
    {
        [Key]
        [Column("Enhet")]
        public string Kod { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }

        public ICollection<Fakturarad> Fakturarader { get; set; } = [];
        public ICollection<Produkt> Produkter { get; set; } = [];
         
    }
}
