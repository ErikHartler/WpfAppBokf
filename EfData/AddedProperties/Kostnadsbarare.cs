using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Kostnadsbarare
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<Kostnadsbarare>
            {
                new() { KostnadsbarareId = "ADM", Beskrivning = "Administration" },
                new() { KostnadsbarareId = "BYGG", Beskrivning = "Byggprojekt" }
            };
            modelBuilder.Entity<Kostnadsbarare>().HasData(items);
        }
    }
}
