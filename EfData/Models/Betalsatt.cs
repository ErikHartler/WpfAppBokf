using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    // =========================================================================
    // 1. BASE TABLES (34 Entities matching AdministrationDB_sqlite_schema-v2.sql)
    // =========================================================================

    [Table("Betalsatt")]
    public partial class Betalsatt
    {
        [Key]
        public string Kod { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }

       
    }
}
