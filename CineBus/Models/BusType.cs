using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CineBus.Models;

[Table("Bus_Types")]
public partial class BusType
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [Column("Total_Seats")]
    public int TotalSeats { get; set; }

    [Column("Layout_Map")]
    public string? LayoutMap { get; set; }

    [InverseProperty("BusType")]
    public virtual ICollection<Bus> Buses { get; set; } = new List<Bus>();
}
