using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Table("Menyval_Person")]
    [PrimaryKey(nameof(Anvandare), nameof(Menyvalsnummer))]
    public partial class MenyvalPerson
    {
        public string Anvandare { get; set; } = string.Empty;
        [ForeignKey(nameof(Anvandare))]
        public Personal? Personal { get; set; }

        public int Menyvalsnummer { get; set; }
        [ForeignKey(nameof(Menyvalsnummer))]
        public Menyval? Menyval { get; set; }

        public int? AnvandAntal { get; set; }
        public string? AnvandSenast { get; set; }
        public int? MakeCmd { get; set; }
    }
}
