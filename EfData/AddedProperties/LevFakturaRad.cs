using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class LevFakturaRad
    {
        public static List<LevFakturaRad> Population()
        {
            return
            [
                new() { LevFakturanummer = 201, Radnummer = 1, ProduktTjanst = "Byggmaterial", Enhet = "Styck", Enhetspris = 4000, Antal = 1, SummaKr = 4000 }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LevFakturaRad>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(LevFakturaRad).Name}");
        }
    }
}
