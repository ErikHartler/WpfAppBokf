using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class RapportRad
    {

        public static List<RapportRad> Population()
        {
            return
            [
                new() { Rapport = "RR", Radnr = 1, KontoFrom = "3001", KontoTom = "3960", Radbenamning = "Intäkter" },
                new() { Rapport = "BR", Radnr = 1, KontoFrom = "1510", KontoTom = "1510", Radbenamning = "Kundfordringar", OmAdderaIB = 1 }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RapportRad>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(RapportRad).Name}");
        }
    }
}
