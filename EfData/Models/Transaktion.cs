using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Table("Transaktion")]
    [PrimaryKey(nameof(Verifikation), nameof(Radnummer))]
    public partial class Transaktion
    {
        public int Verifikation { get; set; }
        [ForeignKey(nameof(Verifikation))]
        public Verifikation? VerifikationNavigation { get; set; }

        public int Radnummer { get; set; }
        public double? DebetKr { get; set; }
        public double? KreditKr { get; set; }

        public string? Konto { get; set; }
        [ForeignKey(nameof(Konto))]
        public Konto? KontoNavigation { get; set; }

        public string? Kostnadsstalle { get; set; }
        [ForeignKey(nameof(Kostnadsstalle))]
        public Kostnadsstalle? KostnadsstalleNavigation { get; set; }
    }
}
