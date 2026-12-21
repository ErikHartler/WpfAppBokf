using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class KontaktpersonKund
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<KontaktpersonKund>
            {
                new() { Kundnummer = 3001, Radnummer = 1, Fornamn = "Sara", Efternamn = "Berg", TelefonDirekt = "08-555 0101" },
                new() { Kundnummer = 3002, Radnummer = 1, Fornamn = "Alex", Efternamn = "Ek" }
            };
            modelBuilder.Entity<KontaktpersonKund>().HasData(items);
        }
    }
}
