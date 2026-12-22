using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Faktura
    {
 
        private static readonly Kund _kund = new () { Kundnummer = 3001, Kundnamn = "Svea Bygg AB" };

        public static List<Faktura> Population()
        {
            return
            [
                new(){
                    Fakturanummer = 100,
                    Fakturadatum = DateTime.Parse("2025-01-10"),
                    Forfallodatum = DateTime.Parse("2025-02-10"),
                    Kundnummer = _kund.Kundnummer,
                    BeloppInklMomsKr = 10000.0,
                    BetaltKr = 10000.0,
                    UtestaendeFordr = 0.0
                },
                new(){
                    Fakturanummer = 101,
                    Fakturadatum = DateTime.Parse("2025-01-10"),
                    Forfallodatum = DateTime.Parse("2025-02-10"),
                    Kundnummer = _kund.Kundnummer,
                    BeloppInklMomsKr = 7500.0,
                    BetaltKr = 7500.0,
                    UtestaendeFordr = 2500.0
                },
                new(){
                    Fakturanummer = 102,
                    Fakturadatum = DateTime.Parse("2025-01-10"),
                    Forfallodatum = DateTime.Parse("2025-02-10"),
                    Kundnummer = _kund.Kundnummer,
                    BeloppInklMomsKr = 5000.0,
                    BetaltKr = 5000.0,
                    UtestaendeFordr = 0.0
                },
                new(){
                    Fakturanummer = 103,
                    Fakturadatum = DateTime.Parse("2025-01-10"),
                    Forfallodatum = DateTime.Parse("2025-02-10"),
                    Kundnummer = _kund.Kundnummer,
                    BeloppInklMomsKr = 5000.0,
                    BetaltKr = 5000.0,
                    UtestaendeFordr = 0.0
                },
                new(){
                    Fakturanummer = 104,
                    Fakturadatum = DateTime.Parse("2025-01-10"),
                    Forfallodatum = DateTime.Parse("2025-02-10"),
                    Kundnummer = _kund.Kundnummer,
                    BeloppInklMomsKr = 5000.0,
                    BetaltKr = 0.0,
                    UtestaendeFordr = 5000.0
                }
            ];
        }
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Faktura>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Faktura).Name}");
        }
    }
}
