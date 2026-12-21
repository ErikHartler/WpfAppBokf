using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Table("MallTransaktioner")]
    [PrimaryKey(nameof(Kortkod), nameof(Radnr))]
    public partial class MallTransaktioner
    {
        public string Kortkod { get; set; } = string.Empty;
        [ForeignKey(nameof(Kortkod))]
        public MallVerifikat? MallVerifikat { get; set; }

        public int Radnr { get; set; }
        public double? DebetProc { get; set; }
        public double? KreditProc { get; set; }

        public string? Konto { get; set; }
        [ForeignKey(nameof(Konto))]
        public Konto? KontoNavigation { get; set; }

        public string? Kostnadsbarare { get; set; }
        [ForeignKey(nameof(Kostnadsbarare))]
        public Kostnadsbarare? KostnadsbarareNavigation { get; set; }

    }
}
