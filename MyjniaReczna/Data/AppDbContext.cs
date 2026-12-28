using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyjniaReczna.Models;

namespace MyjniaReczna.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Service> Services { get; set; }
        public DbSet<TimeSlot> TimeSlots { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<TimeSlot>().HasIndex(t => t.StartsAt).IsUnique();

            builder.Entity<Reservation>().Property(r => r.Status).HasConversion<string>();

            builder.Entity<Reservation>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.UserId);

            builder.Entity<Reservation>()
                .HasOne(r => r.Service)
                .WithMany(s => s.Reservations)
                .HasForeignKey(r => r.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Reservation>()
                .HasOne(r => r.TimeSlot)
                .WithOne(t => t.Reservation)
                .HasForeignKey<Reservation>(r => r.TimeSlotId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = "1", Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = "1" },
                new IdentityRole { Id = "2", Name = "User", NormalizedName = "USER", ConcurrencyStamp = "2" }
            );

            builder.Entity<Service>().HasData(
                new Service { Id = 1, Name = "Mycie podstawowe", Description = "Ręczne mycie nadwozia, felg i szyb, osuszanie ręcznikiem.", Price = 60, DurationMinutes = 60 },
                new Service { Id = 2, Name = "Sprzątanie wnętrza", Description = "Odkurzanie, czyszczenie kokpitu i mycie szyb od środka.", Price = 80, DurationMinutes = 60 },
                new Service { Id = 3, Name = "Mycie z woskowaniem", Description = "Mycie podstawowe i ręczne nakładanie wosku.", Price = 110, DurationMinutes = 90 },
                new Service { Id = 4, Name = "Mycie i wnętrze", Description = "Mycie podstawowe razem ze sprzątaniem wnętrza.", Price = 130, DurationMinutes = 120 },
                new Service { Id = 5, Name = "Pełny pakiet", Description = "Mycie, woskowanie, sprzątanie wnętrza i pranie foteli.", Price = 280, DurationMinutes = 180 }
            );
        }
    }
}
