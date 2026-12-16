using Microsoft.EntityFrameworkCore;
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

        public ICollection<MallVerifikat> MallVerifikat { get; set; } = [];
        public ICollection<MallTransaktioner> MallTransaktioner { get; set; } = [];
        public ICollection<Transaktion> Transaktioner { get; set; } = [];

        public override string ToString()
        {
            return $"{KontoNr} - {Benamning}";
        }

        private static List<Tuple<string, object[]>> ValueStorage { get; } = [
                Tuple.Create("1930", new object[] {"Bank", 0, 0, true, ""}),
         ];
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var betalsatt = new List<Konto>();
            foreach (var role in ValueStorage.ToList())
            {
                var valueToAdd = new Konto   { KontoNr = role.Item1, Benamning = role.Item2[0]?.ToString(), IBDebetKr = Convert.ToDouble(role.Item2[1]), IBKreditKr = Convert.ToDouble(role.Item2[2]), OmDebet = Convert.ToInt32(role.Item2[3]), Skattekonto = role.Item2[4]?.ToString() };
                betalsatt.Add(valueToAdd);
            }
            modelBuilder.Entity<Konto>().HasData(betalsatt);
            Console.WriteLine($"Added {betalsatt.Count} {typeof(Konto).Name}");
        }
    }
}
