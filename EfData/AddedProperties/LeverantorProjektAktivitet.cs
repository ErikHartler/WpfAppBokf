using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class LeverantorProjektAktivitet
    {
        public static List<LeverantorProjektAktivitet> Population()
        {
            var items = new List<LeverantorProjektAktivitet>();
            int aktivitetsnummer = 1;
            int projektnummer = 1;
            foreach (var leverantor in Leverantor.Population())
            {
                items.Add(new LeverantorProjektAktivitet
                {
                    Projektnummer = projektnummer++,
                    Aktivitetsnummer = aktivitetsnummer++,
                    Leverantorsnummer = leverantor.Leverantorsnummer,
                    StartFrom = "2026-01-10",
                    TillOchMed = "2026-12-31"
                });
            }
            return items;
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LeverantorProjektAktivitet>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(LeverantorProjektAktivitet).Name}");
        }
    }
}
