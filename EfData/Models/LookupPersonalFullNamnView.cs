using Microsoft.EntityFrameworkCore;

namespace EfData.Models
{
    [Keyless]
    public class LookupPersonalFullNamnView
    {
        public string Signatur { get; set; } = string.Empty;
        public string Namn { get; set; } = string.Empty;
    }
}
