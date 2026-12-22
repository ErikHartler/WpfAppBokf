using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class MenyvalPersFunkt
    {
        public static List<MenyvalPersFunkt> Population()
        {
            return
            [
                new() { Personalfunktion = "EKO", Menyvalsnummer = 2 },
                new() { Personalfunktion = "SAL", Menyvalsnummer = 1 }            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MenyvalPersFunkt>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(MenyvalPersFunkt).Name}");
        }
    }
}
