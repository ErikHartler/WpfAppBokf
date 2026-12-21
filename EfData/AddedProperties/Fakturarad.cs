using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Fakturarad
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<Fakturarad>
            {
                new() { Fakturanummer = 101, Radnummer = 1, ProduktTjanst = "Byggkonsultation", Enhet = "Timmar", Enhetspris = 1000, Antal = 10, SummaKr = 10000 },
                new() { Fakturanummer = 102, Radnummer = 1, ProduktTjanst = "Projektarbete", Enhet = "Timmar", Enhetspris = 1000, Antal = 5, SummaKr = 5000 },
                new() { Fakturanummer = 103, Radnummer = 1, ProduktTjanst = "Besiktning", Enhet = "Styck", Enhetspris = 7500, Antal = 1, SummaKr = 7500 }
            };
            modelBuilder.Entity<Fakturarad>().HasData(items);
        }
    }
}
