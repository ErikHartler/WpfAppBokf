using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class ProjektAktivitet
    {
        public static List<ProjektAktivitet> Population()
        {
            return
            [
                new() { Projektnummer = 4001, Aktivitetsnummer = 1, Leverantorsnummer = 2001, StartFrom = "2026-01-10", TillOchMed = "2026-12-31" }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProjektAktivitet>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(ProjektAktivitet).Name}");
        }
    }
}
