using Microsoft.EntityFrameworkCore;
using HotelBookingAPI.Models;

namespace HotelBookingAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        public DbSet<Hotel> Hotels { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Hotel>(entity =>
            {
                entity.ToTable("hotels");
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.PartnerId).HasColumnName("partner_id");
                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.City).HasColumnName("city");
                entity.Property(e => e.Address).HasColumnName("address");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.Status).HasColumnName("status");
                entity.Property(e => e.Stars).HasColumnName("stars");
                entity.Property(e => e.Rating).HasColumnName("rating");
                entity.Property(e => e.Image).HasColumnName("image");
            });
        }
    }
}