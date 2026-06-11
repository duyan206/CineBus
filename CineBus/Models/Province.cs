using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CineBus.Models;

[Index("ProvinceName", Name = "UQ__Province__6E2194269331F228", IsUnique = true)]
public partial class Province
{
    [Key]
    public int Id { get; set; }

    [Column("Province_Name")]
    [StringLength(100)]
    public string ProvinceName { get; set; } = null!;

    [InverseProperty("Province")]
    public virtual ICollection<Station> Stations { get; set; } = new List<Station>();
}
