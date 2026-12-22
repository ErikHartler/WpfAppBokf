using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class KontaktpersonLeverantor
    {
        public static List<KontaktpersonLeverantor> Population()
        {
            return
            [
               new() { Leverantorsnummer = 2001, Radnummer = 1, Fornamn = "Kim", Efternamn = "Dahl", TelefonDirekt = "08-555 0102" }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KontaktpersonLeverantor>().HasData(Population());
        }
    }
}
