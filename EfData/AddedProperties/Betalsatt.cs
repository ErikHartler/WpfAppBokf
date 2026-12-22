using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Betalsatt
    {
        public static List<Betalsatt> Population()
        {
            return
            [
                new () { Kod = "Pg", Beskrivning = "Postgiro" },
                new () { Kod = "Bg", Beskrivning = "Bankgiro" }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Betalsatt>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} betalsatt");
        }
    }
}
