using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Keyless]
    public class LookupKontoView
    {
        public string Konto { get; set; } = string.Empty;
        public string? Benamning { get; set; }
    }
}
