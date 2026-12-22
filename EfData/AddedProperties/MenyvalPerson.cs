using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class MenyvalPerson
    {
        public static List<MenyvalPerson> Population()
        {
            return
            [
                new() { Anvandare = "AL", Menyvalsnummer = 1, MakeCmd = 1, AnvandAntal = 0 },
                new() { Anvandare = "AL", Menyvalsnummer = 2, MakeCmd = 1, AnvandAntal = 0 }];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MenyvalPerson>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(MenyvalPerson).Name}");
        }
    }
}
