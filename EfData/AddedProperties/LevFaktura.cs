using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class LevFaktura
    {
        public static List<LevFaktura> Population()
        {
            var items = new List<LevFaktura>();
            int levFakturanummer = 200;
            foreach (var leverantor in Leverantor.Population())
            {
                items.Add(new LevFaktura
                {
                    LevFakturanummer = ++levFakturanummer,
                    Leverantorsnummer = leverantor.Leverantorsnummer,
                    Fakturadatum = "2026-01-15",
                    Forfallodatum = "2026-02-14",
                    BeloppExklMoms = 4000,
                    MomsKr = 1000,
                    BeloppInklMomsKr = 5000,
                    BetaltKr = 0
                });
            }
            return items;
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LevFaktura>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(LevFaktura).Name}")  ;
        }
    }
}
