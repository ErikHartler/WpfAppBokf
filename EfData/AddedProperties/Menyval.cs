using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Menyval
    {
        public static List<Menyval> Population()
        {
            return
            [
                new() { Menyvalsnr = 1, Meny = "FORS", MenyvalNamn = "Kunder", Form = "frm_Kund", Beskrivning = "Kundregister" },
                new() { Menyvalsnr = 2, Meny = "EKON", MenyvalNamn = "Verifikationer", Form = "frm_Verifikation", Beskrivning = "Bokförda verifikationer" }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Menyval>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Menyval).Name}");
        }
    }
}
  