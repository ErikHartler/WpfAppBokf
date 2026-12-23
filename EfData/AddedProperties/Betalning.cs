using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace EfData.Models
{
    public partial class Betalning
    {
        public static List<Betalning> Population()
        {
            var initialPayment =DateTime.Parse("2026-01-10");
            var days = 0;
            var items = new List<Betalning>();
            {
                foreach (Faktura faktura in Faktura.Population())
                {
                    foreach (Betalsatt betalsatt in Models.Betalsatt.Population())
                    {
                        items.Add(new Betalning()
                            {
                                Transdatum = initialPayment.AddDays(days++).AddDays(-1),
                                Betalsatt = betalsatt.Kod,
                                Gironr = 100,
                                Inbetalning = 10000,
                                Kundnr = faktura.Kundnummer,
                                Kundfakturanr = faktura.Fakturanummer,
                                Registreringsdatum = initialPayment.AddDays(days++),
                                Utbetalning = 100,
                                RegistreradAv = "Admin",
                            }
                        );
                    }
                }  
            }
            return items;
        }

            
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Betalning>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Betalning).Name}");
        }
    }
}