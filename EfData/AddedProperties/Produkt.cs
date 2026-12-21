using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Produkt
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<Produkt>
            {
                new() { ProduktTjanst = "KONSULT", Beskrivning = "Konsultarbete", Enhet = "Timmar", Enhetspris = 1000 },
                new() { ProduktTjanst = "BESIKT", Beskrivning = "Besiktning", Enhet = "Styck", Enhetspris = 7500 }
            };
            modelBuilder.Entity<Produkt>().HasData(items);
        }
    }
}
