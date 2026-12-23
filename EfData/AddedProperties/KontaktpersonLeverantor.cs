using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class KontaktpersonLeverantor
    {
        public static List<KontaktpersonLeverantor> Population()
        {
            var items = new List<KontaktpersonLeverantor>();
            foreach (var leverantor in Leverantor.Population())
            {
                int radnr = 1;
                items.Add(new KontaktpersonLeverantor
                {
                    Leverantorsnummer = leverantor.Leverantorsnummer,
                    Radnummer = radnr,
                    Fornamn = $"Sara{leverantor.Leverantorsnummer} {radnr}",
                    Efternamn = "Berg",
                    TelefonDirekt = $"08-555 010{radnr}"
                });
                radnr++;
                items.Add(new KontaktpersonLeverantor
                {
                    Leverantorsnummer = leverantor.Leverantorsnummer,
                    Radnummer = radnr,
                    Fornamn = $"Alex{leverantor.Leverantorsnummer} {radnr}",
                    Efternamn = "Holm",
                    TelefonDirekt = $"08-555 010{radnr}"
                });
            }
            return items;
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KontaktpersonLeverantor>().HasData(Population());
        }
    }
}
