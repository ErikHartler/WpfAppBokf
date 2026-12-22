using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    public partial class Personalfunktion
    {

        public static List<Personalfunktion> Population()
        {
            return
            [
                new(){
                    PersonalfunktionId = "EKO",
                    Beskrivning = "Ekonomi"
                },
                new(){
                    PersonalfunktionId = "SAL",
                    Beskrivning = "Sälj"
                },
                new(){
                    PersonalfunktionId = "KONS",
                    Beskrivning = "Konsult hos kund"
                },
            ];
        }
       
        public static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Personalfunktion>().HasData(Population());
            Console.WriteLine($"Added {Population().Count} {typeof(Personalfunktion).Name}");
        }
    }
}
