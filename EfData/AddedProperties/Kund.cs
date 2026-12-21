using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Kund
    {
 
    
        private static List<Tuple<int, object[]>> ValueStorage { get; } = [
             Tuple.Create(3001, new object[] { "Svea Bygg AB" }),
            Tuple.Create(3002, new object[] { "Another Customer" }),
         ];

        public static void SeedData(ModelBuilder modelBuilder)
        {
            List<Kund> items = new List<Kund>();
            foreach (var item in ValueStorage.ToList())
            {
                var valueToAdd = new Kund { 
                    Kundnummer = item.Item1, 
                    Kundnamn = item.Item2[0] as string 
                };
                items.Add(valueToAdd);
            }
            modelBuilder.Entity<Kund>().HasData(items);
            Console.WriteLine($"Added {items.Count} {typeof(Kund).Name}");
        }
    }
}
