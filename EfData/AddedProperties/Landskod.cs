using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Landskod
    {
        public static List<Landskod> Population()
        {
            return
            [
                new() { Kod = "SWE", Land = "Sverige" },
                new() { Kod = "UK", Land = "Storbritannien" }
            ];
        }
        
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Landskod>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Landskod).Name}");
        }
    }
}
