using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Meny
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<Meny>
            {
                new() { MenyId = "FORS", Beskrivning = "Försäljning", Presentationsordning = 1 },
                new() { MenyId = "EKON", Beskrivning = "Ekonomi", Presentationsordning = 2 }
            };
            modelBuilder.Entity<Meny>().HasData(items);
        }
    }
}
