using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CineBus.Models;

[Index("BusNumber", Name = "UQ__Buses__8AC4D41BC00A92EA", IsUnique = true)]
public partial class Bus
{
    [Key]
    public int Id { get; set; }

    [Column("Bus_Type_Id")]
    public int BusTypeId { get; set; }

    [Column("Bus_Number")]
    [StringLength(20)]
    [Unicode(false)]
    public string BusNumber { get; set; } = null!;

    [StringLength(20)]
    public string? Status { get; set; }

    [ForeignKey("BusTypeId")]
    [InverseProperty("Buses")]
    public virtual BusType BusType { get; set; } = null!;

    [InverseProperty("Bus")]
    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
