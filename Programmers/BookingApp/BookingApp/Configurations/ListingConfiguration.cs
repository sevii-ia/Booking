using BookingApp.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingApp.Configurations
{
    public class ListingConfiguration : IEntityTypeConfiguration<Listing>
    {
        public void Configure(EntityTypeBuilder<Listing> builder)
        {
            builder.HasKey(l => l.Id);
            builder.Property(l => l.Title).IsRequired().HasMaxLength(150);
            builder.Property(l => l.Description).IsRequired();
            builder.Property(l => l.PricePerDay).HasColumnType("decimal(18,2)");

            builder.HasMany(l => l.Photos)
                   .WithOne(p => p.Listing)
                   .HasForeignKey(p => p.ListingId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(l => l.Bookings)
                   .WithOne(b => b.Listing)
                   .HasForeignKey(b => b.ListingId);
        }
    }
}