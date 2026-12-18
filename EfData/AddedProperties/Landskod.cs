using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Landskod
    {

        private static List<Tuple<string, string>> ValueStorage { get; } = [
               Tuple.Create("SWE", "Sverige"),
            Tuple.Create("UK", "Storbritannien"),
        ];
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var betalsatt = new List<Landskod>();
            foreach (var role in ValueStorage.ToList())
            {
                var valueToAdd = new Landskod { Kod = role.Item1, Land = role.Item2 };
                betalsatt.Add(valueToAdd);
            }
            modelBuilder.Entity<Landskod>().HasData(betalsatt);
            Console.WriteLine($"Added {betalsatt.Count} {typeof(Landskod).Name}");
        }
    }
}
