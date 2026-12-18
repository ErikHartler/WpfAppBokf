using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Kontoklass

    {

        private static List<Tuple<int, string>> ValueStorage { get; } = [

            Tuple.Create(1, "Tillgångar"),
            Tuple.Create(2, "Skulder"),
            Tuple.Create(3, "Intäkter"),
            Tuple.Create(4, "Kostnader"),
         ];
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var betalsatt = new List<Kontoklass>();
            foreach (var role in ValueStorage.ToList())
            {
                var item = new Kontoklass { Id = role.Item1, Beskrivning = role.Item2};
                betalsatt.Add(item);
            }
            modelBuilder.Entity<Kontoklass>().HasData(betalsatt);
            Console.WriteLine($"Added {betalsatt.Count} {typeof(Kontoklass).Name}");
        }
    }
}
