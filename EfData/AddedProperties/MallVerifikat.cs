using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class MallVerifikat
    {
        public static List<MallVerifikat> Population()
        {
            return
            [
               new() { Kortkod = "KUND", Konto100Proc = "1510", OmDebet100Proc = 1, Anvands = "Kundfaktura", Frekvens = "Manuell", Belopp100Proc = 100 }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MallVerifikat>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(MallVerifikat).Name}");
        }
    }
}
