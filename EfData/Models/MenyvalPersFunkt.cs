using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Table("Menyval_Pers_funkt")]
    [PrimaryKey(nameof(Personalfunktion), nameof(Menyvalsnummer))]
    public partial class MenyvalPersFunkt
    {
        public string Personalfunktion { get; set; } = string.Empty;
        [ForeignKey(nameof(Personalfunktion))]
        public Personalfunktion? PersonalfunktionNavigation { get; set; }

        public int Menyvalsnummer { get; set; }
    }
}
