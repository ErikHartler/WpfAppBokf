using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Installning
    { 
        public static void SeedData_(ModelBuilder modelBuilder)
        {
            var installningar = new List<Installning>();
             
            var valueToAdd = new Installning { BokforingsarFrom = DateTime.Parse("2023-05-01"), BokforingsarTom = DateTime.Parse("2024-04-30"), Bolagsnamn = "Ditt Företag AB", Organisationsnr = "123456-7890", KontoIngMoms = "2641", KontoUtgMoms = "2611", KontoMomsAvstamning = "2650", KontoIntakterFrom = "3001", KontoIntakterTom = "3999", KontoIntakterKund = "1510", KontoFordranFrom = "1501", KontoFordranTom = "1599", KontoFordranKund = "1510" };
            installningar.Add(valueToAdd);
             
            modelBuilder.Entity<Installning>().HasData(installningar);
            Console.WriteLine($"Added {installningar.Count} {typeof(Installning).Name}");
        }


        private static List<Tuple<DateTime, object[]>> ValueStorage { get; } = [
            Tuple.Create(DateTime.Parse("2023-05-01"), new object[] {
                DateTime.Parse("2024-04-30"), "Ditt Företag AB", "123456-7890", "2641", "2611", "2650", "3001", "3999", "1510", "1501", "1599", "1510"
            })
            ];
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var bokforingsar = new List<Installning>();
            foreach (var role in ValueStorage.ToList())
            {
                //BokforingsarFrom = DateTime.Parse("2023-05-01"), BokforingsarTom = DateTime.Parse("2024-04-30"), Bolagsnamn = "Ditt Företag AB", Organisationsnr = "123456-7890", KontoIngMoms = "2641", KontoUtgMoms = "2611", KontoMomsAvstamning = "2650", KontoIntakterFrom = "3001", KontoIntakterTom = "3999", KontoIntakterKund = "1510", KontoFordranFrom = "1501", KontoFordranTom = "1599", KontoFordranKund = "1510" }
                var valueToAdd = new Installning { BokforingsarFrom = (DateTime)role.Item1, BokforingsarTom = (DateTime)role.Item2[0],
                    Bolagsnamn = (string)role.Item2[1], Organisationsnr = (string)role.Item2[2], KontoIngMoms = (string)role.Item2[3], KontoUtgMoms = (string)role.Item2[4], KontoMomsAvstamning = (string)role.Item2[5], KontoIntakterFrom = (string)role.Item2[6], KontoIntakterTom = (string)role.Item2[7], KontoIntakterKund = (string)role.Item2[8], KontoFordranFrom = (string)role.Item2[9], KontoFordranTom = (string)role.Item2[10], KontoFordranKund = (string)role.Item2[11] };
                bokforingsar.Add(valueToAdd);
            }
            modelBuilder.Entity<Installning>().HasData(bokforingsar);
            Console.WriteLine($"Added {bokforingsar.Count} {typeof(Installning).Name}");
        }
    }
}
