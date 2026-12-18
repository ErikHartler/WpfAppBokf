using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Installningar
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var item = new Installningar() { BokforingsarFrom = DateTime.Parse("2023-05-01"), BokforingsarTom = DateTime.Parse("2024-04-30"), Bolagsnamn = "Ditt Företag AB", Organisationsnr = "123456-7890", KontoIngMoms = "2641", KontoUtgMoms = "2611", KontoMomsAvstamning = "2650", KontoIntakterFrom = "3001", KontoIntakterTom = "3999", KontoIntakterKund = "1510", KontoFordranFrom = "1501", KontoFordranTom = "1599", KontoFordranKund = "1510" };
            modelBuilder.Entity<Installningar>().HasData(item);
            Console.WriteLine($"Added {item.BokforingsarFrom} {typeof(Installningar).Name}");
        }
    }
}
