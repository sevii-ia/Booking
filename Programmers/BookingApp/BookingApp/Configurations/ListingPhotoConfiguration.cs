using BookingApp.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingApp.Configurations
{
    public class ListingPhotoConfiguration : IEntityTypeConfiguration<ListingPhoto>
    {
        public void Configure(EntityTypeBuilder<ListingPhoto> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Url).IsRequired();

            builder.HasOne(p => p.Listing)
                   .WithMany(l => l.Photos)
                   .HasForeignKey(p => p.ListingId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}