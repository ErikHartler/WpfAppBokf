using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class ProjektAktivitet
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<ProjektAktivitet>
            {
                new() { Projektnummer = 4001, Aktivitetsnummer = 1, Leverantorsnummer = 2001, StartFrom = "2026-01-10", TillOchMed = "2026-12-31" }
            };
            modelBuilder.Entity<ProjektAktivitet>().HasData(items);
        }
    }
}
