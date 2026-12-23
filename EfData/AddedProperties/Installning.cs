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
            List<Konto> kontolista = Konto.Population();
            return
            [
               new Installning
                {
                    BokforingsarFrom = DateTime.Parse("2026-01-01"),
                    BokforingsarTom = DateTime.Parse("2026-12-31"),
                    Bolagsnamn = "Ditt Företag AB",
                    Organisationsnr = "123456-7890",
                    KontoIngMoms = "2641",
                    KontoUtgMoms = "2611",
                    KontoMomsAvstamning = "2650",
                    KontoIntakterFrom = "3001",
                    KontoIntakterTom = "3740",
                    KontoIntakterKund = "3001",
                    KontoFordranFrom = "1510",
                    KontoFordranTom = "1510",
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
