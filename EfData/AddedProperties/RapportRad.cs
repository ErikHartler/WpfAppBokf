using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class RapportRad
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<RapportRad>
            {
                new() { Rapport = "RR", Radnr = 1, KontoFrom = "3001", KontoTom = "3960", Radbenamning = "Intäkter" },
                new() { Rapport = "BR", Radnr = 1, KontoFrom = "1510", KontoTom = "1510", Radbenamning = "Kundfordringar", OmAdderaIB = 1 }
            };
            modelBuilder.Entity<RapportRad>().HasData(items);
        }
    }
}
