using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CineBus.Models;

public partial class Route
{
    [Key]
    public int Id { get; set; }

    [Column("Departure_Station_Id")]
    public int DepartureStationId { get; set; }

    [Column("Arrival_Station_Id")]
    public int ArrivalStationId { get; set; }

    [Column("Distance_Km", TypeName = "decimal(6, 2)")]
    public decimal DistanceKm { get; set; }

    [Column("Duration_Estimated")]
    public TimeOnly DurationEstimated { get; set; }

    [Column("Base_Price", TypeName = "decimal(12, 2)")]
    public decimal BasePrice { get; set; }

    [ForeignKey("ArrivalStationId")]
    [InverseProperty("RouteArrivalStations")]
    public virtual Station ArrivalStation { get; set; } = null!;

    [ForeignKey("DepartureStationId")]
    [InverseProperty("RouteDepartureStations")]
    public virtual Station DepartureStation { get; set; } = null!;

    [InverseProperty("Route")]
    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
