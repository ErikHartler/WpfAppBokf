using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Rapport
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<Rapport>
            {
                new() { RapportId = "RR", Benamning = "Resultaträkning", OmTeckenvandning = 1 },
                new() { RapportId = "BR", Benamning = "Balansräkning", OmKol2IB = 1 }
            };
            modelBuilder.Entity<Rapport>().HasData(items);
        }
    }
}
