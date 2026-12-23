using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Fakturarad
    {
        public static List<Fakturarad> Population()
        {
            var fakturor = Faktura.Population();
            var enheter= Models.Enhet.Population();
            var produkter = Models.Produkt.Population();

            var items = new List<Fakturarad>();
            int itemNumber = 1;
            foreach(Faktura faktura in fakturor)
            {
                foreach(var enhet in enheter)
                {
                    int antal = 1;
                    foreach(var produkt in produkter)
                    {
                        items.Add(new Fakturarad()
                        {
                            Fakturanummer = faktura.Fakturanummer,
                            Radnummer = itemNumber++,
                            ProduktTjanst = produkt.Beskrivning,
                            Enhet = enhet.Kod,
                            Enhetspris = produkt.Enhetspris ,
                            Antal = antal,
                            SummaKr = produkt.Enhetspris* antal
                        });
                        antal++;
                    }
                }
            }
            return items;
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Fakturarad>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Fakturarad).Name}");
        }
    }
}
