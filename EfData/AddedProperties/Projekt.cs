using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Projekt
    {
        public static List<Projekt> Population()
        {
            return
            [
                new() { Projektnr = 4001, Kundnr = 3001, Kod = "BYGG", Beskrivning = "Byggprojekt", Projektledare = "AL", StartFrom = "2026-01-10", TillOchMed = "2026-12-31", Timpris = 1000 }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Projekt>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Projekt).Name}");
        }
    }
}
