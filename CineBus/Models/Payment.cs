using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CineBus.Models;

[Index("TransactionCode", Name = "UQ__Payments__1B76151D437C9F38", IsUnique = true)]
public partial class Payment
{
    [Key]
    public int Id { get; set; }

    [Column("Booking_Id")]
    public int BookingId { get; set; }

    [Column("Payment_Method")]
    [StringLength(20)]
    public string PaymentMethod { get; set; } = null!;

    [Column("Transaction_Code")]
    [StringLength(100)]
    [Unicode(false)]
    public string? TransactionCode { get; set; }

    [Column("Amount_Paid", TypeName = "decimal(12, 2)")]
    public decimal AmountPaid { get; set; }

    [Column("Payment_Time", TypeName = "datetime")]
    public DateTime? PaymentTime { get; set; }

    [Column("Payment_Status")]
    [StringLength(20)]
    public string? PaymentStatus { get; set; }

    [ForeignKey("BookingId")]
    [InverseProperty("Payments")]
    public virtual Booking Booking { get; set; } = null!;
}
