using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Meny
    {
        public static List<Meny> Population()
        {
            return
            [
                new() { MenyId = "FORS", Beskrivning = "Försäljning", Presentationsordning = 1 },
                new() { MenyId = "EKON", Beskrivning = "Ekonomi", Presentationsordning = 2 }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Meny>().HasData(Population());
        }
    }
}
