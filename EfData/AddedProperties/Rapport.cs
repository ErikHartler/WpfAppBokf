using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Rapport
    {
        public static List<Rapport> Population()
        {
            return
            [
                new() { RapportId = "RR", Benamning = "Resultaträkning", OmTeckenvandning = 1 },
                new() { RapportId = "BR", Benamning = "Balansräkning", OmKol2IB = 1 }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Rapport>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Rapport).Name}");
        }
    }
}
