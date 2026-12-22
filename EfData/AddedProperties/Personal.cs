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
        public static List<Personal> Population()
        {
            return
            [
                new(){
                    Signatur = "AL",
                    Fornamn = "Anna",
                    Efternamn = "Lind",
                    Personalfunktion = personalfunktioner.First().PersonalfunktionId,
                },
                new(){
                    Signatur = "PJ",
                    Fornamn = "Pelle",
                    Efternamn = "Jöns",
                    Personalfunktion = personalfunktioner.First().PersonalfunktionId,
                },
            ];
        }
     
        public static void SeedData(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Personal>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Personal).Name}");
        }
    }
}
