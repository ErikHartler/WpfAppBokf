using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class LevFaktura
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<LevFaktura>
            {
                new() { LevFakturanummer = 201, Leverantorsnummer = 2001, Fakturadatum = "2026-01-15", Forfallodatum = "2026-02-14", BeloppExklMoms = 4000, MomsKr = 1000, BeloppInklMomsKr = 5000, BetaltKr = 0 }
            };
            modelBuilder.Entity<LevFaktura>().HasData(items);
        }
    }
}
