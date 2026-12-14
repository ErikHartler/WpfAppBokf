using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Personal")]
    public class Personal
    {
        [Key]
        public string Signatur { get; set; } = string.Empty;

        public string? Fornamn { get; set; }
        public string? Efternamn { get; set; }
        public string? Telefonnummer { get; set; }
        public string? Mobiltelefon { get; set; }

        public string? Personalfunktion { get; set; }
        [ForeignKey(nameof(Personalfunktion))]
        public Personalfunktion? PersonalfunktionNavigation { get; set; }

        public int? IntroViaknappar { get; set; }

        public ICollection<MenyvalPerson> Menyval { get; set; } = new List<MenyvalPerson>();
        public ICollection<Projekt> LeddaProjekt { get; set; } = new List<Projekt>();
    }
}
