using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Valuta
    {

        public static List<Valuta> Population()
        {
            return
            [
                new() { Kod = "SEK", Benamning = "Svenska kronor" },
                new() { Kod = "EUR", Benamning = "Euros" }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Valuta>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Valuta).Name}");
        }
    }
}
