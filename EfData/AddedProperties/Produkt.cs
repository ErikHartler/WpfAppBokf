using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Produkt
    {
        public static List<Produkt> Population()
        {
            return
            [
                new() { ProduktTjanst = "KONSULT", Beskrivning = "Konsultarbete", Enhet = "Timmar", Enhetspris = 1000 },
                new() { ProduktTjanst = "BESIKT", Beskrivning = "Besiktning", Enhet = "Styck", Enhetspris = 7500 }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Produkt>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Produkt).Name}");
        }
    }
}
