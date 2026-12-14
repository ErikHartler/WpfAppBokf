using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("MallVerifikat")]
    public class MallVerifikat
    {
        [Key]
        public string Kortkod { get; set; } = string.Empty;

        public string? Konto100Proc { get; set; }
        [ForeignKey(nameof(Konto100Proc))]
        public Konto? Konto { get; set; }

        public int? OmDebet100Proc { get; set; }
        public string? Anvands { get; set; }
        public string? Frekvens { get; set; }
        public double? Belopp100Proc { get; set; }
        public int? OmKundnrSpec { get; set; }

        public ICollection<MallTransaktioner> MallTransaktioner { get; set; } = new List<MallTransaktioner>();
    }
}
