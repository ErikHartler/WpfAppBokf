using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class KontaktpersonKund
    {
        public static List<KontaktpersonKund> Population()
        {
            var items = new List<KontaktpersonKund>();
            foreach (var kund in Kund.Population())
            {
                int radnr = 1;
                items.Add(new KontaktpersonKund
                {
                    Kundnummer = kund.Kundnummer,
                    Radnummer = radnr,
                    Fornamn = $"Sara{kund.Kundnummer} {radnr}",
                    Efternamn = "Berg",
                    TelefonDirekt = $"08-555 010{radnr}"
                });
                radnr++; 
                items.Add(new KontaktpersonKund
                {
                    Kundnummer = kund.Kundnummer,
                    Radnummer = radnr,
                    Fornamn = $"Alex{kund.Kundnummer} {radnr}",
                    Efternamn = "Holm",
                    TelefonDirekt = $"08-555 010{radnr}"
                });

            }
            return items;

           
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<KontaktpersonKund>().HasData(Population());
        }
    }
}
