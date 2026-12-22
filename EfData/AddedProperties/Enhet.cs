using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Enhet
    {

        public static List<Enhet> Population()
        {
            return
            [
                 new(){
                    Kod = "Dagar",
                    Beskrivning = "Dagar"
                },
                new(){
                    Kod = "Lic",
                    Beskrivning = "Licenser"
                },
                new()
                {
                    Kod = "Mil",
                    Beskrivning = "Antal mil (vid milersättning)"
                },
                new()
                {
                    Kod = "Timmar",
                    Beskrivning = "Timmar"
                },
                new()
                {
                    Kod = "Styck",
                    Beskrivning = "Styck"
                },
                new()
                {
                    Kod = "Totalt",
                    Beskrivning = "Totalt"
                }
            ];
        }

        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Enhet>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Enhet).Name}");
        }
    }
}
