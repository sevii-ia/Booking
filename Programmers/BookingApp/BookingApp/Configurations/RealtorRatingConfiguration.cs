using BookingApp.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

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
            builder.HasOne(r => r.Realtor)
                    .WithMany(u => u.RealtorRatingsReceived)
                    .HasForeignKey(r => r.RealtorId)
                    .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Client)
                    .WithMany(u => u.RealtorRatingsGiven)
                    .HasForeignKey(r => r.ClientId)
                    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}