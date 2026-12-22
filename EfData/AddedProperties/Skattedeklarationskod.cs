using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Skattedeklarationskod
    {
        public static List<Skattedeklarationskod> Population()
        {
            return
            [
                new() { Kod = "2.19", Benamning = "Kundfordringar",FaltKod="7251" },//7251
                new() { Kod = "2.26", Benamning = "Kassa, bank och redovisningsmedel",FaltKod="7281" },//7281
                new() { Kod = "2.27", Benamning = "Bundet eget kapital",FaltKod="7301" },//7301
                new() { Kod = "2.48", Benamning = "Övr skulder",FaltKod="8026" },//8026
                new() { Kod = "2.49", Benamning = "Skatteskulder",FaltKod="7368" },//7368
                new() { Kod = "3.1", Benamning = "Nettoomsättning",FaltKod="7410" },//7410
                new() { Kod = "3.16", Benamning = "Övriga ränteintäkter och liknande resultatposter",FaltKod="7417" },//7417
                new() { Kod = "3.8", Benamning = "Personalkostnader",FaltKod="7514" },//7514
                new() { Kod = "3.11", Benamning = "Övriga rörelsekostnader",FaltKod="7517" },//7517
                new() { Kod = "3.18", Benamning = "Räntekostnader och liknande resultatposter",FaltKod="7522" },//7522
                new() { Kod = "3.26", Benamning = "Skatt på årets resultat",FaltKod="7528" },//7528
                new() { Kod = "3.27", Benamning = "Årets resultat",FaltKod="7650,7670" },//7650,7670
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Skattedeklarationskod>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Skattedeklarationskod).Name}");
        }
    }
}
