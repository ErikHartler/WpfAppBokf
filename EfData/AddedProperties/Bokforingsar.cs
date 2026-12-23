using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Bokforingsar
    {
        public static List<Bokforingsar> Population()
        {
            return
            [
                 new(){
                    BokforingsarId = "2025",
                    Start = DateTime.Parse("2025-04-30"),
                    Slut = DateTime.Parse("2026-05-01"), 
                    OmStangt = true,
                },
                new(){
                    BokforingsarId = "2026",
                    Start = DateTime.Parse("2026-04-30"),
                    Slut = DateTime.Parse("2027-05-01"),
                    OmStangt=false,
                }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bokforingsar>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Bokforingsar).Name}");
        }
    }
}
