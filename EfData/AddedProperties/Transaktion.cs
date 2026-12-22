using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Transaktion
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<Transaktion>
            {
                new() { Verifikation = 501, Radnummer = 1, Konto = "1510", DebetKr = 10000, KreditKr = 0, Kostnadsstalle = "BYGG" },
                new() { Verifikation = 501, Radnummer = 2, Konto = "3001", DebetKr = 0, KreditKr = 10000, Kostnadsstalle = "BYGG" }
            };
            modelBuilder.Entity<Transaktion>().HasData(items);
        }
    }
}
