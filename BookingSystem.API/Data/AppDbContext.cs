using BookingSystem.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BookingSystem.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();
}