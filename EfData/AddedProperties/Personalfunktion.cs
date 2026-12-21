using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Personalfunktion
    {
     

        private static List<Tuple<string, string>> ValueStorage { get; } = [
             Tuple.Create("EKO", "Ekonomi"),
            Tuple.Create("SAL", "Sälj"),
            Tuple.Create("KONS", "Konsult hos kund"),
        ];
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var betalsatt = new List<Personalfunktion>();
            foreach (var role in ValueStorage.ToList())
            {
                var valueToAdd = new Personalfunktion { PersonalfunktionId = role.Item1, Beskrivning = role.Item2 };
                betalsatt.Add(valueToAdd);
            }
            modelBuilder.Entity<Personalfunktion>().HasData(betalsatt);
            Console.WriteLine($"Added {betalsatt.Count} {typeof(Personalfunktion).Name}");
        }
    }
}
