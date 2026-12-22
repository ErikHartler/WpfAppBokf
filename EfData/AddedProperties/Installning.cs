using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Installning
    {
         
        public static List<Installning> Population()
        {
            return
            [
               new Installning
                {
                    BokforingsarFrom = DateTime.Parse("2026-01-01"),
                    BokforingsarTom = DateTime.Parse("2026-12-31"),
                    Bolagsnamn = "Ditt Företag AB",
                    Organisationsnr = "123456-7890",
                    KontoIngMoms = "2640",
                    KontoUtgMoms = "2610",
                    KontoMomsAvstamning = "2650",
                    KontoIntakterFrom = "3000",
                    KontoIntakterTom = "3999",
                    KontoIntakterKund = "3010",
                    KontoFordranFrom = "1500",
                    KontoFordranTom = "1599",
                    KontoFordranKund = "1510",
                }
            ];
        }
      
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Installning>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Installning).Name}");
        }
    }
}
