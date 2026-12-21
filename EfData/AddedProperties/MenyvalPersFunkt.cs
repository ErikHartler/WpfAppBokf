using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class MenyvalPersFunkt
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<MenyvalPersFunkt>
            {
                new() { Personalfunktion = "EKO", Menyvalsnummer = 2 },
                new() { Personalfunktion = "SAL", Menyvalsnummer = 1 }
            };
            modelBuilder.Entity<MenyvalPersFunkt>().HasData(items);
        }
    }
}
