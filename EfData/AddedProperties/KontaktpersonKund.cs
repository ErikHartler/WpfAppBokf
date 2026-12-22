using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class KontaktpersonKund
    {
        public static List<KontaktpersonKund> Population()
        {
            return
            [
               new() { Kundnummer = 3001, Radnummer = 1, Fornamn = "Sara", Efternamn = "Berg", TelefonDirekt = "08-555 0101" },
               new() { Kundnummer = 3002, Radnummer = 1, Fornamn = "Alex", Efternamn = "Ek" }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<KontaktpersonKund>().HasData(Population());
        }
    }
}
