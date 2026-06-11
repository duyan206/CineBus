using System;
using System.Collections.Generic;
using CineBus.Models;
using Microsoft.EntityFrameworkCore;

namespace CineBus.Data;

public partial class CineBusDbProContext : DbContext
{
    public CineBusDbProContext()
    {
    }

    public CineBusDbProContext(DbContextOptions<CineBusDbProContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<BookingItem> BookingItems { get; set; }

    public virtual DbSet<Bus> Buses { get; set; }

    public virtual DbSet<BusType> BusTypes { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Province> Provinces { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<CineBus.Models.Route> Routes { get; set; }

    public virtual DbSet<Station> Stations { get; set; }

    public virtual DbSet<Trip> Trips { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bookings__3214EC07AF8EA1AC");

            entity.Property(e => e.BookingStatus).HasDefaultValue("Giữ chỗ");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.DiscountAmount).HasDefaultValue(0m);

            entity.HasOne(d => d.User).WithMany(p => p.Bookings).HasConstraintName("FK__Bookings__User_I__5FB337D6");
        });

        modelBuilder.Entity<BookingItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Booking___3214EC075FD6C913");

            entity.HasOne(d => d.Booking).WithMany(p => p.BookingItems).HasConstraintName("FK__Booking_I__Booki__6383C8BA");

            entity.HasOne(d => d.Trip).WithMany(p => p.BookingItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Booking_I__Trip___6477ECF3");
        });

        modelBuilder.Entity<Bus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Buses__3214EC074D35AF44");

            entity.Property(e => e.Status).HasDefaultValue("Hoạt động");

            entity.HasOne(d => d.BusType).WithMany(p => p.Buses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Buses__Bus_Type___4BAC3F29");
        });

        modelBuilder.Entity<BusType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bus_Type__3214EC07A83453F6");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Payments__3214EC0756C4BB63");

            entity.Property(e => e.PaymentStatus).HasDefaultValue("Đang xử lý");
            entity.Property(e => e.PaymentTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Booking).WithMany(p => p.Payments).HasConstraintName("FK__Payments__Bookin__6C190EBB");
        });

        modelBuilder.Entity<Province>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Province__3214EC07C9073E62");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Roles__3214EC07667C77DF");
        });

        modelBuilder.Entity<CineBus.Models.Route>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Routes__3214EC07EA76E591");

            entity.HasOne(d => d.ArrivalStation).WithMany(p => p.RouteArrivalStations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Routes__Arrival___4F7CD00D");

            entity.HasOne(d => d.DepartureStation).WithMany(p => p.RouteDepartureStations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Routes__Departur__4E88ABD4");
        });

        modelBuilder.Entity<Station>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Stations__3214EC070D427E5E");

            entity.HasOne(d => d.Province).WithMany(p => p.Stations).HasConstraintName("FK__Stations__Provin__440B1D61");
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Trips__3214EC071881A377");

            entity.Property(e => e.TripStatus).HasDefaultValue("Chưa chạy");

            entity.HasOne(d => d.Bus).WithMany(p => p.Trips)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Trips__Bus_Id__5629CD9C");

            entity.HasOne(d => d.Driver).WithMany(p => p.Trips).HasConstraintName("FK__Trips__Driver_Id__571DF1D5");

            entity.HasOne(d => d.Route).WithMany(p => p.Trips)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Trips__Route_Id__5535A963");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07D6C77FD0");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Users__Role_Id__3E52440B");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
