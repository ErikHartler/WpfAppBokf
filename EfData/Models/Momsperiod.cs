using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Table("Momsperioder")]
    [PrimaryKey(nameof(MomsperiodStart), nameof(MomsperiodSlut))]
    public partial class Momsperiod
    {
        public string MomsperiodStart { get; set; } = string.Empty;
        public string MomsperiodSlut { get; set; } = string.Empty;
        public string? SenasteInbetDatum { get; set; }
        public int? Verifikationsnr { get; set; }
    }
}
