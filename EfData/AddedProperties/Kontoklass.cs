using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Kontoklass

    {
        public static List<Kontoklass> Population()
        {
            return
            [
                new(){
                    Id = 1,
                    Beskrivning = "Tillgångar"},
                    new(){
                        Id = 2,
                        Beskrivning = "Skulder"
                    },
                    new(){
                        Id = 3,
                        Beskrivning = "Intäkter"
                    },
                    new(){
                        Id = 4,
                        Beskrivning = "Kostnader"   
                    },
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Kontoklass>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Kontoklass).Name}");
        }
    }
}
