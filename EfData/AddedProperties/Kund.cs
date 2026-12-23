using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Kund
    {

        public static List<Kund> Population()
        {
            return
            [
                new() { Kundnummer = 3001, Kundnamn = "Svea Bygg AB", },
                new() { Kundnummer = 3002, Kundnamn = "Another Customer" }
            ];
        }
       
        public static void SeedData(ModelBuilder modelBuilder)
        {
        
            modelBuilder.Entity<Kund>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Kund).Name}");
        }
    }
}
