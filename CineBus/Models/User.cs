using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CineBus.Models;

[Index("Phone", Name = "UQ__Users__5C7E359E00A7325B", IsUnique = true)]
[Index("Email", Name = "UQ__Users__A9D105341E435908", IsUnique = true)]
public partial class User
{
    [Key]
    public int Id { get; set; }

    [Column("Role_Id")]
    public int RoleId { get; set; }

    [Column("Full_Name")]
    [StringLength(100)]
    public string FullName { get; set; } = null!;

    [StringLength(15)]
    [Unicode(false)]
    public string Phone { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? Email { get; set; }

    [Column("Password_Hash")]
    [StringLength(255)]
    [Unicode(false)]
    public string PasswordHash { get; set; } = null!;

    [Column("Is_Active")]
    public bool? IsActive { get; set; }

    [Column("Created_At", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    [ForeignKey("RoleId")]
    [InverseProperty("Users")]
    public virtual Role Role { get; set; } = null!;

    [InverseProperty("Driver")]
    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
