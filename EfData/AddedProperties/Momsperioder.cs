using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Momsperiod
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<Momsperiod>
            {
                new() { MomsperiodStart = "2026-01-01", MomsperiodSlut = "2026-03-31" }
            };
            modelBuilder.Entity<Momsperiod>().HasData(items);
        }
    }
}
