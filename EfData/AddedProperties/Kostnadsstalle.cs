using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Kostnadsstalle
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<Kostnadsstalle>
            {
                new() { KostnadsstalleId = "ADM", Beskrivning = "Administration" },
                new() { KostnadsstalleId = "BYGG", Beskrivning = "Byggprojekt" }
            };
            modelBuilder.Entity<Kostnadsstalle>().HasData(items);
        }
    }
}
