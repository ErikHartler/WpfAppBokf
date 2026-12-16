using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    // =========================================================================
    // 1. BASE TABLES (34 Entities matching AdministrationDB_sqlite_schema-v2.sql)
    // =========================================================================

    [Table("Betalsatt")]
    public class Betalsatt
    {
        [Key]
        public string Kod { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }

        private static List<Tuple<string,string>> ValueStorage { get; } = [Tuple.Create("Pg", "Postgiro"), Tuple.Create("Bg", "Bankgiro")];
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var betalsatt = new List<Betalsatt>();
            foreach (var role in ValueStorage.ToList())
            {
                var valueToAdd = new Betalsatt { Kod = role.Item1, Beskrivning = role.Item2 };
                betalsatt.Add(valueToAdd);
            }
            modelBuilder.Entity<Betalsatt>().HasData(betalsatt);
            Console.WriteLine($"Added {betalsatt.Count} betalsatt");
        }
    }
}
