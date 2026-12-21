using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Table("LevFakturaRad")]
    [PrimaryKey(nameof(LevFakturanummer), nameof(Radnummer))]
    public partial class LevFakturaRad
    {
        public int LevFakturanummer { get; set; }
        [ForeignKey(nameof(LevFakturanummer))]
        public LevFaktura? LevFaktura { get; set; }

        public int Radnummer { get; set; }
        public string? ProduktTjanst { get; set; }
        public double? Enhetspris { get; set; }
        public string? Enhet { get; set; }
        public double? SummaKr { get; set; }
        public double? Antal { get; set; }
    }
}
