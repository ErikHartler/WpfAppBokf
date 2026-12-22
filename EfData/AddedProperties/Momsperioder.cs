using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Momsperiod
    {

        public static List<Momsperiod> Population()
        {
            return
            [
                new() { MomsperiodStart = "2026-01-01", MomsperiodSlut = "2026-03-31" }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Momsperiod>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Momsperiod).Name}");
        }
    }
}
