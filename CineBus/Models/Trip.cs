using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CineBus.Models;

[Index("BusId", "DepartureDate", "DepartureTime", Name = "uq_bus_schedule", IsUnique = true)]
public partial class Trip
{
    [Key]
    public int Id { get; set; }

    [Column("Route_Id")]
    public int RouteId { get; set; }

    [Column("Bus_Id")]
    public int BusId { get; set; }

    [Column("Driver_Id")]
    public int? DriverId { get; set; }

    [Column("Departure_Date")]
    public DateOnly DepartureDate { get; set; }

    [Column("Departure_Time")]
    public TimeOnly DepartureTime { get; set; }

    [Column("Actual_Price", TypeName = "decimal(12, 2)")]
    public decimal ActualPrice { get; set; }

    [Column("Trip_Status")]
    [StringLength(20)]
    public string? TripStatus { get; set; }

    [InverseProperty("Trip")]
    public virtual ICollection<BookingItem> BookingItems { get; set; } = new List<BookingItem>();

    [ForeignKey("BusId")]
    [InverseProperty("Trips")]
    public virtual Bus Bus { get; set; } = null!;

    [ForeignKey("DriverId")]
    [InverseProperty("Trips")]
    public virtual User? Driver { get; set; }

    [ForeignKey("RouteId")]
    [InverseProperty("Trips")]
    public virtual Route Route { get; set; } = null!;
}
