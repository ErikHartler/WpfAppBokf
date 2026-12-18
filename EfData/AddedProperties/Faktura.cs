using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Faktura
    {
 
        private static Kund kund = new Kund { Kundnummer = 3001, Kundnamn = "Svea Bygg AB" };
        private static List<Tuple<int, object[]>> ValueStorage { get; } = [
             Tuple.Create(101, new object[] { DateTime.Parse("2026-01-10"), DateTime.Parse("2026-02-10"),kund,10000.0,10000.0,0.0 }),
            Tuple.Create(102, new object[] { DateTime.Parse("2020-01-10"), DateTime.Parse("2020-02-10"),kund,5000.0,1000.0,0.0 }),
            Tuple.Create(103, new object[] { DateTime.Parse("2099-01-10"), DateTime.Parse("2099-02-10"),kund,7500.0 ,0.0,7500.0 })
         ];

        public static void SeedData(ModelBuilder modelBuilder)
        {
            List<Faktura> items = new List<Faktura>();
            foreach (var item in ValueStorage.ToList())
            {
                var valueToAdd = new Faktura { 
                    Kundnummer = item.Item1, 
                    Fakturadatum = item.Item2[0] as DateTime?, 
                    Forfallodatum = item.Item2[1] as DateTime?, 
                    Kund = item.Item2[2] as Kund,
                    BeloppInklMomsKr = item.Item2[3] as double?,
                    BetaltKr = item.Item2[4] as double?,
                    UtestaendeFordr = item.Item2[5] as double? };
                items.Add(valueToAdd);
            }
            modelBuilder.Entity<Faktura>().HasData(items);
            Console.WriteLine($"Added {items.Count} {typeof(Faktura).Name}");
        }
    }
}
