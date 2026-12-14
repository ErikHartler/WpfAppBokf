using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Keyless]
    public class LookupKundView
    {
        public int Kundnummer { get; set; }
        public string? Kundnamn { get; set; }
        public string? Ort { get; set; }
    }
}
