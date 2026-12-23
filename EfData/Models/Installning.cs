using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Table("Installningar")]
    public partial class Installning
    {
        [Key]
        public DateTime BokforingsarFrom { get; set; } 

        public DateTime BokforingsarTom { get; set; }
        public string? Bolagsnamn { get; set; }
        public string? Organisationsnr { get; set; }
        public string? KontoIngMoms { get; set; }

        [ForeignKey(nameof(KontoIngMoms))]
        public virtual Konto? KontoIngMomsNavigation { get; set; }
        public string? KontoUtgMoms { get; set; }

        [ForeignKey(nameof(KontoUtgMoms))]
        public virtual Konto? KontoUtgMomsNavigation { get; set; }

        public string? KontoMomsAvstamning { get; set; }

        [ForeignKey(nameof(KontoMomsAvstamning))]
        public virtual Konto? KontoMomsAvstamningNavigation { get; set; }


        public string? KontoIntakterFrom { get; set; }

        [ForeignKey(nameof(KontoIntakterFrom))]
        public virtual Konto? KontoIntakterFromNavigation { get; set; }

        public string? KontoIntakterTom { get; set; }

        [ForeignKey(nameof(KontoIntakterTom))]
        public virtual Konto? KontoIntakterTomNavigation { get; set; }

        public string? KontoIntakterKund { get; set; }

        [ForeignKey(nameof(KontoIntakterKund))]
        public virtual Konto? KontoIntakterKundNavigation { get; set; }

        public string? KontoFordranFrom { get; set; }

        [ForeignKey(nameof(KontoFordranFrom))]
        //public virtual Konto? KontoFordranFromNavigation { get; set; }

        public string? KontoFordranTom { get; set; }

        [ForeignKey(nameof(KontoFordranTom))]
        public virtual Konto? KontoFordranTomNavigation { get; set; }

        public string? KontoFordranKund { get; set; }

        [ForeignKey(nameof(KontoFordranKund))]
        public virtual Konto? KontoFordranKundNavigation { get; set; }

    }
}
