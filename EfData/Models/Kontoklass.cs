using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfData.Models
{
    [Index(nameof(Beskrivning), IsUnique = true)]
    public partial class Kontoklass
    {
        public Kontoklass()
        {
        }

        [Display(Name = "Kontoklass")]
        public int Id { get; set; } 
#nullable enable
        [Display(Name = "Beskrivning")]
        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")] 
        public string? Beskrivning { get; set; }
#nullable restore
      
    }
}
