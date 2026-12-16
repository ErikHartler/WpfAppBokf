using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Enhet")]
    public class Enhet
    {
        [Key]
        [Column("Enhet")]
        public string Kod { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }

        public ICollection<Fakturarad> Fakturarader { get; set; } = [];
        public ICollection<Produkt> Produkter { get; set; } = [];

        private static List<Tuple<string, string>> ValueStorage { get; } = [ 
            Tuple.Create("Dagar", "Dagar"), 
            Tuple.Create("Lic", "Licenser"),
            Tuple.Create("Mil", "Antal mil (vid milersättning)"),
            Tuple.Create("Timmar", "Timmar"),
            Tuple.Create("Styck", "Styck"),
            Tuple.Create("Totalt", "Totalt")
        ];
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var betalsatt = new List<Enhet>();
            foreach (var role in ValueStorage.ToList())
            {
                var valueToAdd = new Enhet { Kod = role.Item1, Beskrivning = role.Item2 };
                betalsatt.Add(valueToAdd);
            }
            modelBuilder.Entity<Enhet>().HasData(betalsatt);
            Console.WriteLine($"Added {betalsatt.Count} {typeof(Enhet).Name}");
        }
    }
}
