using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Leverantor
    {

        public static List<Leverantor> Population()
        {
            return
            [
                new() { Leverantorsnummer = 2001, Namn = "Nordisk Material AB", Adress = "Industrivägen 1", Postnummer = "111 22", Ort = "Stockholm", Land = "SWE" },
                new() { Leverantorsnummer = 2002, Namn = "Italienskt Material AB", Adress = "Via industriale 1", Postnummer = "111 22", Ort = "Stockholm", Land = "SWE" }
            ];
        }

        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Leverantor>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Leverantor).Name}");
        }
    }
}
