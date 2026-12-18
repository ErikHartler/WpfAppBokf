using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Table("Fakturarad")]
    [PrimaryKey(nameof(Fakturanummer), nameof(Radnummer))]
    public partial class Fakturarad
    {
        public int Fakturanummer { get; set; }
        [ForeignKey(nameof(Fakturanummer))]
        public Faktura? Faktura { get; set; }

        public int Radnummer { get; set; }
        public string? ProduktTjanst { get; set; }
        public double? Enhetspris { get; set; }

        public string? Enhet { get; set; }
        [ForeignKey(nameof(Enhet))]
        public Enhet? EnhetNavigation { get; set; }

        public double? SummaKr { get; set; }
        public double? Antal { get; set; }
    }
}
