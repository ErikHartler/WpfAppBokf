using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Index(nameof(Benamning), IsUnique = true)]
    public partial class Valuta
    {
        [Key]
        [StringLength(4, MinimumLength = 4)]
        [Display(Name = "Kod")]
        [Column(TypeName = "varchar(4)")] public string Kod { get; set; } = null!;

        [Display(Name = "Benämning")]
        [MaxLength(450)]
        [Column(TypeName = "varchar(450)")] public string Benamning { get; set; } = null!;
    }
}
