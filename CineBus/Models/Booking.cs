using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CineBus.Models;

public partial class Booking
{
    [Key]
    public int Id { get; set; }

    [Column("User_Id")]
    public int? UserId { get; set; }

    [Column("Guest_Name")]
    [StringLength(100)]
    public string? GuestName { get; set; }

    [Column("Guest_Phone")]
    [StringLength(15)]
    [Unicode(false)]
    public string? GuestPhone { get; set; }

    [Column("Guest_Email")]
    [StringLength(100)]
    [Unicode(false)]
    public string? GuestEmail { get; set; }

    [Column("Total_Amount", TypeName = "decimal(12, 2)")]
    public decimal TotalAmount { get; set; }

    [Column("Discount_Amount", TypeName = "decimal(12, 2)")]
    public decimal? DiscountAmount { get; set; }

    [Column("Final_Amount", TypeName = "decimal(12, 2)")]
    public decimal FinalAmount { get; set; }

    [Column("Booking_Status")]
    [StringLength(20)]
    public string? BookingStatus { get; set; }

    [Column("Pickup_Location")]
    [StringLength(255)]
    public string? PickupLocation { get; set; }

    [Column("Dropoff_Location")]
    [StringLength(255)]
    public string? DropoffLocation { get; set; }

    [Column("Created_At", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [InverseProperty("Booking")]
    public virtual ICollection<BookingItem> BookingItems { get; set; } = new List<BookingItem>();

    [InverseProperty("Booking")]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    [ForeignKey("UserId")]
    [InverseProperty("Bookings")]
    public virtual User? User { get; set; }
}
