using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Personal
    {
        private static List<Personalfunktion> personalfunktioner = new List<Personalfunktion>
            {
                new() { PersonalfunktionId = "EKO", Beskrivning = "Ekonomi" },
                new() { PersonalfunktionId = "SAL", Beskrivning = "Sälj" },
                new() { PersonalfunktionId = "KONS", Beskrivning = "Konsult hos kund" },
            };
        private static List<Tuple<string, object?[]>> ValueStorage { get; } = [
           Tuple.Create("AL", new object?[] { "Anna", "Lind" }),
            Tuple.Create("PJ", new object?[] { "Pelle", "Jöns" }),
        ];
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var personalList = new List<Personal>();
            foreach (var person in ValueStorage.ToList())
            {
                var valueToAdd = new Personal { 
                    Signatur = person.Item1, 
                    Fornamn = person.Item2[0] as string, 
                    Efternamn = person.Item2[1] as string, 
                    Personalfunktion= personalfunktioner.First().PersonalfunktionId
                };
                personalList.Add(valueToAdd);
            }
            modelBuilder.Entity<Personal>().HasData(personalList);
            Console.WriteLine($"Added {personalList.Count} {typeof(Personal).Name}");
        }
    }
}
