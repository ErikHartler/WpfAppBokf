using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Valuta
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var valutor = new List<Valuta>
            {
                new() { Kod = "SEK", Benamning = "Svenska kronor" },
                new() { Kod = "EUR", Benamning = "Euros" }
            };

            modelBuilder.Entity<Valuta>().HasData(valutor);
        }
    }
}
