using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Bokforingsar
    {

        private static List<Tuple<string, object[]>> ValueStorage { get; } = [
             Tuple.Create("2025", new object[] { DateTime.Parse("2025-04-30"),DateTime.Parse("2026-05-01"),true, }),
             Tuple.Create("2026", new object[] { DateTime.Parse("2026-04-30"),DateTime.Parse("2027-05-01"),false, }),
         ];
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var bokforingsar = new List<Bokforingsar>();
            foreach (var role in ValueStorage.ToList())
            {
                var valueToAdd = new Bokforingsar { BokforingsarId = role.Item1, Start = (DateTime)role.Item2[0], Slut = (DateTime)role.Item2[1], OmStangt = (bool)role.Item2[2] };
                bokforingsar.Add(valueToAdd);
            }
            modelBuilder.Entity<Bokforingsar>().HasData(bokforingsar);
            Console.WriteLine($"Added {bokforingsar.Count} {typeof(Bokforingsar).Name}");
        }
    }
}
