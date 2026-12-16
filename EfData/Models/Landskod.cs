using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Landskod")]
    public class Landskod
    {
        [Key]
        [Column("Landskod")]
        public string Kod { get; set; } = string.Empty;

        public string? Land { get; set; }

        public ICollection<Leverantor> Leverantorer { get; set; } = [];

        private static List<Tuple<string, string>> ValueStorage { get; } = [
            Tuple.Create("SWE", "Sverige"),
            Tuple.Create("UK", "Storbritannien"),
        ];
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var betalsatt = new List<Landskod>();
            foreach (var role in ValueStorage.ToList())
            {
                var valueToAdd = new Landskod { Kod = role.Item1, Land = role.Item2 };
                betalsatt.Add(valueToAdd);
            }
            modelBuilder.Entity<Landskod>().HasData(betalsatt);
            Console.WriteLine($"Added {betalsatt.Count} {typeof(Landskod).Name}");
        }
    }
}
