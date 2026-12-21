using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class MallVerifikat
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var items = new List<MallVerifikat>
            {
                new() { Kortkod = "KUND", Konto100Proc = "1510", OmDebet100Proc = 1, Anvands = "Kundfaktura", Frekvens = "Manuell", Belopp100Proc = 100 }
            };
            modelBuilder.Entity<MallVerifikat>().HasData(items);
        }
    }
}
