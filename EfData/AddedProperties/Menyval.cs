using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Menyval
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<Menyval>
            {
                new() { Menyvalsnr = 1, Meny = "FORS", MenyvalNamn = "Kunder", Form = "frm_Kund", Beskrivning = "Kundregister" },
                new() { Menyvalsnr = 2, Meny = "EKON", MenyvalNamn = "Verifikationer", Form = "frm_Verifikation", Beskrivning = "Bokförda verifikationer" }
            };
            modelBuilder.Entity<Menyval>().HasData(items);
        }
    }
}
