using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Betalsatt
    {
        private static List<Tuple<string, string>> ValueStorage { get; } = [Tuple.Create("Pg", "Postgiro"), Tuple.Create("Bg", "Bankgiro")];
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var betalsatt = new List<Betalsatt>();
            foreach (var role in ValueStorage)
            {
                var valueToAdd = new Betalsatt { Kod = role.Item1, Beskrivning = role.Item2 };
                betalsatt.Add(valueToAdd);
            }
            modelBuilder.Entity<Betalsatt>().HasData(betalsatt);
            Console.WriteLine($"Added {betalsatt.Count} betalsatt");
        }
    }
}
