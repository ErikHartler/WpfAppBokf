using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Faktura
    {
 
        private static readonly Kund _kund = new () { Kundnummer = 3001, Kundnamn = "Svea Bygg AB" };

        public static List<Faktura> Population()
        {
            int initialFakturaNummer = 100;
            int initialMonths = 1;
            var kunder = Kund.Population();
            var items = new List<Faktura>();
            foreach (Kund kund in kunder)
            {
                items.Add(new Faktura()
                {
                    Fakturanummer = initialFakturaNummer++,
                    Fakturadatum = DateTime.Parse("2025-01-10").AddMonths(initialMonths++),
                    Forfallodatum = DateTime.Parse("2025-02-10").AddMonths(initialMonths++),
                    Kundnummer = kund.Kundnummer,
                    BeloppInklMomsKr = 10000.0,
                    BetaltKr = 10000.0,
                    UtestaendeFordr = 0.0
                });
                items.Add(new Faktura()
                {
                    Fakturanummer = initialFakturaNummer++,
                    Fakturadatum = DateTime.Parse("2025-01-11"),
                    Forfallodatum = DateTime.Parse("2025-02-11"),
                    Kundnummer = _kund.Kundnummer,
                    BeloppInklMomsKr = 7500.0,
                    BetaltKr = 7500.0,
                    UtestaendeFordr = 2500.0
                });
            }
            return items;
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Faktura>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Faktura).Name}");
        }
    }
}
