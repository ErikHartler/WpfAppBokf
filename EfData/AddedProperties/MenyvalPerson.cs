using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class MenyvalPerson
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<MenyvalPerson>
            {
                new() { Anvandare = "AL", Menyvalsnummer = 1, MakeCmd = 1, AnvandAntal = 0 },
                new() { Anvandare = "AL", Menyvalsnummer = 2, MakeCmd = 1, AnvandAntal = 0 }
            };
            modelBuilder.Entity<MenyvalPerson>().HasData(items);
        }
    }
}
