using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Transaktion
    {

        public static List<Transaktion> Population()
        {
            return
            [
                new() { Verifikation = 501, Radnummer = 1, Konto = "1510", DebetKr = 10000, KreditKr = 0, Kostnadsstalle = "BYGG" },
                new() { Verifikation = 501, Radnummer = 2, Konto = "3001", DebetKr = 0, KreditKr = 10000, Kostnadsstalle = "BYGG" }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Transaktion>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Transaktion).Name}");
        }
    }
}
