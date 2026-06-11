using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CineBus.Models;

public partial class Station
{
    [Key]
    public int Id { get; set; }

    [Column("Province_Id")]
    public int ProvinceId { get; set; }

    [Column("Station_Name")]
    [StringLength(150)]
    public string StationName { get; set; } = null!;

    [StringLength(255)]
    public string? Address { get; set; }

    [ForeignKey("ProvinceId")]
    [InverseProperty("Stations")]
    public virtual Province Province { get; set; } = null!;

    [InverseProperty("ArrivalStation")]
    public virtual ICollection<Route> RouteArrivalStations { get; set; } = new List<Route>();

    [InverseProperty("DepartureStation")]
    public virtual ICollection<Route> RouteDepartureStations { get; set; } = new List<Route>();
}
