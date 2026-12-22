using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Leverantor
    {
        public static void SeedData_(ModelBuilder modelBuilder)
        {
            var items = new List<Leverantor>
            {
                new() { Leverantorsnummer = 2001, Namn = "Nordisk Material AB", Adress = "Industrivägen 1", Postnummer = "111 22", Ort = "Stockholm", Land = "SWE" }
            };
            modelBuilder.Entity<Leverantor>().HasData(items);
        }

        private static List<Tuple<int, object[]>> ValueStorage { get; } = [
            Tuple.Create(2001, new object[] {"Nordisk Material AB", "Industrivägen 1", "111 22", "Stockholm", "SWE" }),
            Tuple.Create(2002, new object[] {"Italienskt Material AB", "Via industriale 1", "111 22", "Stockholm", "SWE" }),
        ];
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var betalsatt = new List<Leverantor>();
            foreach (var role in ValueStorage.ToList())
            {
                var valueToAdd = new Leverantor { Leverantorsnummer = role.Item1, Namn = (string)role.Item2[0], Adress = (string)role.Item2[1], Postnummer = (string)role.Item2[2], Ort = (string)role.Item2[3], Land = (string)role.Item2[4] };
                betalsatt.Add(valueToAdd);
            }
            modelBuilder.Entity<Leverantor>().HasData(betalsatt);
            Console.WriteLine($"Added {betalsatt.Count} {typeof(Leverantor).Name}");
        }
    }
}
