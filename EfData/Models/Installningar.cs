using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Installningar")]
    public class Installningar
    {
        [Key]
        public string BokforingsarFrom { get; set; } = string.Empty;

        public string? BokforingsarTom { get; set; }
        public string? Bolagsnamn { get; set; }
        public string? Organisationsnr { get; set; }
        public string? KontoIngMoms { get; set; }
        public string? KontoUtgMoms { get; set; }
        public string? KontoMomsAvstamning { get; set; }
        public string? KontoIntakterFrom { get; set; }
        public string? KontoIntakterTom { get; set; }
        public string? KontoIntakterKund { get; set; }
        public string? KontoFordranFrom { get; set; }
        public string? KontoFordranTom { get; set; }
        public string? KontoFordranKund { get; set; }

        public static void SeedData(ModelBuilder modelBuilder)
        {
            var item = new Installningar() { BokforingsarFrom = "2023", BokforingsarTom = "2023", Bolagsnamn = "Ditt Företag AB", Organisationsnr = "123456-7890", KontoIngMoms = "2641", KontoUtgMoms = "2611", KontoMomsAvstamning = "2650", KontoIntakterFrom = "3001", KontoIntakterTom = "3999", KontoIntakterKund = "1510", KontoFordranFrom = "1501", KontoFordranTom = "1599", KontoFordranKund = "1510" };
            modelBuilder.Entity<Installningar>().HasData(item);
            Console.WriteLine($"Added {item.BokforingsarFrom} {typeof(Installningar).Name}");
        }
    }
}
