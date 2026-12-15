using HotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace HotelBooking.Infrastructure.Data;

public class HotelBookingDbContext: DbContext{
    public HotelBookingDbContext(DbContextOptions<HotelBookingDbContext> options): base(options){

    }

    public DbSet<Hotel> Hotels {get; set;}
    public DbSet<RoomType> RoomTypes {get; set;}
    public DbSet<Room> Rooms {get; set;}
    public DbSet<Guest> Guests {get; set;}
    public DbSet<Reservation> Reservations {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder){
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Reservation>()
        .HasOne(r=>r.Guest)
        .WithMany(g=>g.Reservations)
        .HasForeignKey(r=>r.GuestId)
        .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reservation>()
        .HasOne(r => r.RoomType)
        .WithMany(rt => rt.Reservations)
        .HasForeignKey(r => r.RoomTypeId)
        .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RoomType>()
        .HasOne(rt => rt.Hotel)
        .WithMany(h=>h.RoomTypes)
        .HasForeignKey(rt=>rt.HotelId)
        .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Room>()
        .HasOne(r=>r.RoomType)
        .WithMany(rt=>rt.Rooms)
        .HasForeignKey(r => r.RoomTypeId)
        .OnDelete(DeleteBehavior.Restrict);

    }
    
}