using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Projekt
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<Projekt>
            {
                new() { Projektnr = 4001, Kundnr = 3001, Kod = "BYGG", Beskrivning = "Byggprojekt", Projektledare = "AL", StartFrom = "2026-01-10", TillOchMed = "2026-12-31", Timpris = 1000 }
            };
            modelBuilder.Entity<Projekt>().HasData(items);
        }
    }
}
