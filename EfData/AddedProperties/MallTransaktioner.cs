using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class MallTransaktioner
    {
        public static List<MallTransaktioner> Population()
        {
            return
            [
                new() { Kortkod = "KUND", Radnr = 1, Konto = "1510", DebetProc = 100, KreditProc = 0 },
                new() { Kortkod = "KUND", Radnr = 2, Konto = "3001", DebetProc = 0, KreditProc = 100 }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MallTransaktioner>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(MallTransaktioner).Name}");
        }
    } 
    
}
