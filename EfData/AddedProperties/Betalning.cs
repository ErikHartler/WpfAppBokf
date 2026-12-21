using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Betalning
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var betalningar = new List<Betalning>
            {
                new()
                {
                    Transdatum = "2026-02-10",
                    Betalsatt = "Pg",
                    Gironr = 101,
                    Inbetalning = 10000,
                    Kundnr = 3001,
                    Kundfakturanr = 101,
                    Registreringsdatum = "2026-02-10",
                    RegistreradAv = "Admin"
                },
                new()
                {
                    Transdatum = "2020-02-10",
                    Betalsatt = "Bg",
                    Gironr = 102,
                    Inbetalning = 1000,
                    Kundnr = 3001,
                    Kundfakturanr = 102,
                    Registreringsdatum = "2020-02-10",
                    RegistreradAv = "Admin"
                }
            };
            modelBuilder.Entity<Betalning>().HasData(betalningar);
            Console.WriteLine($"Added {betalningar.Count} {typeof(Betalning).Name}");
        }
    }
}