using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class LevFakturaRad
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<LevFakturaRad>
            {
                new() { LevFakturanummer = 201, Radnummer = 1, ProduktTjanst = "Byggmaterial", Enhet = "Styck", Enhetspris = 4000, Antal = 1, SummaKr = 4000 }
            };
            modelBuilder.Entity<LevFakturaRad>().HasData(items);
        }
    }
}
