using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Otel.Data.Entities;
using System.Reflection.Emit;

namespace Otel.Data
{
    public class MyContext : IdentityDbContext<AppUser, AppRole, int> // (kalıtım)
    {
        public MyContext()
        {
        }

        public MyContext(DbContextOptions<MyContext> options) : base(options) { }


        public DbSet<Booking> Booking { get; set; } = default!;
        public DbSet<BookingGuest> BookingGuest { get; set; } = default!;
        public DbSet<Guest> Guest { get; set; } = default!;
        public DbSet<Room> Room { get; set; } = default!;
        public DbSet<RoomPricing> RoomPricing => Set<RoomPricing>();
        public DbSet<RoomType> RoomType { get; set; } = default!;



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<AppUser>().ToTable("AspNetUsers").HasKey(uc => uc.Id);
            builder.Entity<AppRole>().ToTable("AspNetRoles").HasKey(uc => uc.Id);

            builder.Entity<Guest>().HasIndex(g => g.TC).IsUnique();

            // RoomType (1) -> Room (N)
            builder.Entity<Room>()
             .HasOne(r => r.RoomType)
             .WithMany(rt => rt.Rooms)
             .HasForeignKey(r => r.RoomTypeId)
             .OnDelete(DeleteBehavior.Restrict);

            // Room (1) -> RoomPricing (N)
            builder.Entity<RoomPricing>()
             .HasOne(rp => rp.Room)
             .WithMany(r => r.RoomPricings)
             .HasForeignKey(rp => rp.RoomId)
             .OnDelete(DeleteBehavior.Cascade);

            // Booking (N) -> Room (1)
            builder.Entity<Booking>()
             .HasOne(bk => bk.Room)
             .WithMany(r => r.Bookings)
             .HasForeignKey(bk => bk.RoomId)
             .OnDelete(DeleteBehavior.Restrict);

            // BookingGuest (N:1) Booking
            builder.Entity<BookingGuest>()
             .HasOne(bg => bg.Booking)
             .WithMany(bk => bk.BookingGuests)
             .HasForeignKey(bg => bg.BookingId)
             .OnDelete(DeleteBehavior.Cascade);

            // BookingGuest (N:1) Guest
            builder.Entity<BookingGuest>()
             .HasOne(bg => bg.Guest)
             .WithMany(g => g.BookingGuests)
             .HasForeignKey(bg => bg.GuestId)
             .OnDelete(DeleteBehavior.Restrict);

            // Benzersiz Oda Numarası
            builder.Entity<Room>()
             .HasIndex(r => r.OdaNumarasi)
             .IsUnique();
            // Fiyat hassasiyeti
            builder.Entity<RoomPricing>()
                   .Property(p => p.Pricing)
                   .HasPrecision(18, 2);
            
        }
    }
}
