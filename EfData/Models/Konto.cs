using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Konto")]
    public partial class Konto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("Konto")]
        public string Kontonummer { get; set; } = string.Empty;

        [Column("arsredovisningsrad")]
        public string? Arsredovisningsrad { get; set; }

        public string? Benamning { get; set; }
        public decimal? IbDebetKr { get; set; }
        public decimal? IbKreditKr { get; set; }
        public bool? OmDebet { get; set; }
        public string? Skattekonto { get; set; }
        public int? Kontoklass { get; set; }
        public virtual Kontoklass? KontoklassNavigation { get; set; }
        public ICollection<MallVerifikat> MallVerifikat { get; set; } = [];
        public ICollection<MallTransaktioner> MallTransaktioner { get; set; } = [];
        public ICollection<Transaktion> Transaktioner { get; set; } = [];

        public override string ToString()
        {
            return $"{Kontonummer} - {Benamning}";
        }

       
    }
}
