using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class LevFakturaRad
    {
        public static List<LevFakturaRad> Population()
        {
            var items = new List<LevFakturaRad>();
            foreach (var faktura in LevFaktura.Population())
            {
                int radnr = 1;
                foreach (var tjanst in Produkt.Population())
                {
                    foreach (var enhet in Models.Enhet.Population())
                    {
                        items.Add(new LevFakturaRad
                        {
                            LevFakturanummer = faktura.LevFakturanummer,
                            Radnummer = radnr++,
                            ProduktTjanst = tjanst.Beskrivning,
                            Enhet = enhet.Beskrivning,
                            Enhetspris = 1000+ radnr,
                            Antal = radnr,
                            SummaKr = (1000 + radnr)*radnr
                        });
                    }
                }
            }
            return items;
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LevFakturaRad>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(LevFakturaRad).Name}");
        }
    }
}
