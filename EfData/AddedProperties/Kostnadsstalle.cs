using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Kostnadsstalle
    {
        public static List<Kostnadsstalle> Population()
        {
            return
            [
                new() { KostnadsstalleId = "ADM", Beskrivning = "Administration" },
                new() { KostnadsstalleId = "BYGG", Beskrivning = "Byggprojekt" }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Kostnadsstalle>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Kostnadsstalle).Name}");
        }
    }
}
