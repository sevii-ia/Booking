using BookingApp.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingApp.Configurations
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.CheckInDate).IsRequired();
            builder.Property(b => b.CheckOutDate).IsRequired();

            builder.HasOne(b => b.Client)
               .WithMany(u => u.Bookings)
               .HasForeignKey(b => b.ClientId)
               .OnDelete(DeleteBehavior.Cascade);


            builder.HasOne(b => b.Listing)
                   .WithMany()
                   .HasForeignKey(b => b.ListingId)
                   .OnDelete(DeleteBehavior.Restrict);
            

        }
    }
}