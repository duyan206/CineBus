using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CineBus.Models;

[Table("Booking_Items")]
[Index("TripId", "SeatCode", Name = "uq_trip_seat", IsUnique = true)]
public partial class BookingItem
{
    [Key]
    public int Id { get; set; }

    [Column("Booking_Id")]
    public int BookingId { get; set; }

    [Column("Trip_Id")]
    public int TripId { get; set; }

    [Column("Seat_Code")]
    [StringLength(10)]
    [Unicode(false)]
    public string SeatCode { get; set; } = null!;

    [Column("Ticket_Price", TypeName = "decimal(12, 2)")]
    public decimal TicketPrice { get; set; }

    [ForeignKey("BookingId")]
    [InverseProperty("BookingItems")]
    public virtual Booking Booking { get; set; } = null!;

    [ForeignKey("TripId")]
    [InverseProperty("BookingItems")]
    public virtual Trip Trip { get; set; } = null!;
}
