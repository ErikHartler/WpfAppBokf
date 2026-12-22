using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Verifikation
    {
        public static List<Verifikation> Population()
        {
            return
            [
                new() { VerifikationNr = 501, Beskrivning = "Kundfaktura 101", Transaktionsdatum = "2026-01-10", Bokforingsdatum = "2026-01-10", Kundnummer = 3001, Fakturanr = 101, DebetKr = 10000, KreditKr = 10000 }    
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Verifikation>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Verifikation).Name}");
        }
    }
}
