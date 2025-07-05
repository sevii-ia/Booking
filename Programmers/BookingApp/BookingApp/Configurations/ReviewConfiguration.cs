using BookingApp.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingApp.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Comment).IsRequired();
            builder.Property(r => r.Rating).IsRequired();

            builder.HasOne(r => r.Listing)
                   .WithMany(l => l.Reviews)
                   .HasForeignKey(r => r.ListingId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}