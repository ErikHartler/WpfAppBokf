using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Konto")]
    public class Konto
    {
        [Key]
        [Column("Konto")]
        public string KontoNr { get; set; } = string.Empty;

        [Column("arsredovisningsrad")]
        public string? Arsredovisningsrad { get; set; }

        public string? Benamning { get; set; }
        public double? IBDebetKr { get; set; }
        public double? IBKreditKr { get; set; }
        public int? OmDebet { get; set; }
        public string? Skattekonto { get; set; }

        public ICollection<MallVerifikat> MallVerifikat { get; set; } = new List<MallVerifikat>();
        public ICollection<MallTransaktioner> MallTransaktioner { get; set; } = new List<MallTransaktioner>();
        public ICollection<Transaktion> Transaktioner { get; set; } = new List<Transaktion>();

        public override string ToString()
        {
            return $"{KontoNr} - {Benamning}";
        }
    }
}
