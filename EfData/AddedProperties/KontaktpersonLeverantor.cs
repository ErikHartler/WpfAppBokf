using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class KontaktpersonLeverantor
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<KontaktpersonLeverantor>
            {
                new() { Leverantorsnummer = 2001, Radnummer = 1, Fornamn = "Kim", Efternamn = "Dahl", TelefonDirekt = "08-555 0102" }
            };
            modelBuilder.Entity<KontaktpersonLeverantor>().HasData(items);
        }
    }
}
