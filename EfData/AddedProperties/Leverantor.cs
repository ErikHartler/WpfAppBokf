using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Leverantor
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<Leverantor>
            {
                new() { Leverantorsnummer = 2001, Namn = "Nordisk Material AB", Adress = "Industrivägen 1", Postnummer = "111 22", Ort = "Stockholm", Land = "SWE" }
            };
            modelBuilder.Entity<Leverantor>().HasData(items);
        }
    }
}
