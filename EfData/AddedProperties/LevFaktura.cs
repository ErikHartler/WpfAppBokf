using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class LevFaktura
    {
        public static List<LevFaktura> Population()
        {
            return
            [
                new() { LevFakturanummer = 201, Leverantorsnummer = 2001, Fakturadatum = "2026-01-15", Forfallodatum = "2026-02-14", BeloppExklMoms = 4000, MomsKr = 1000, BeloppInklMomsKr = 5000, BetaltKr = 0 },
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LevFaktura>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(LevFaktura).Name}")  ;
        }
    }
}
