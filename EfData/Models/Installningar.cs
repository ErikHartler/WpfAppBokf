using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Installningar")]
    public partial class Installningar
    {
        [Key]
        public DateTime BokforingsarFrom { get; set; } 

        public DateTime BokforingsarTom { get; set; }
        public string? Bolagsnamn { get; set; }
        public string? Organisationsnr { get; set; }
        public string? KontoIngMoms { get; set; }
        public string? KontoUtgMoms { get; set; }
        public string? KontoMomsAvstamning { get; set; }
        public string? KontoIntakterFrom { get; set; }
        public string? KontoIntakterTom { get; set; }
        public string? KontoIntakterKund { get; set; }
        public string? KontoFordranFrom { get; set; }
        public string? KontoFordranTom { get; set; }
        public string? KontoFordranKund { get; set; }
 
    }
}
