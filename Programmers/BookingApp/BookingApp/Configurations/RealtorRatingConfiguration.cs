using BookingApp.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingApp.Configurations
{
    public class RealtorRatingConfiguration : IEntityTypeConfiguration<RealtorRating>
    {
        public void Configure(EntityTypeBuilder<RealtorRating> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Rating).IsRequired();

            builder.HasOne(r => r.Realtor)
                   .WithMany()
                   .HasForeignKey(r => r.RealtorId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}