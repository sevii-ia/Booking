using BookingApp.Entities;
using BookingApp.Configurations;
using Microsoft.EntityFrameworkCore;

namespace BookingApp
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Listing> Listings { get; set; }
        public DbSet<ListingPhoto> ListingPhotos { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<RealtorRating> RealtorRatings { get; set; }
        public DbSet<AdminLog> AdminLogs { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new BookingConfiguration());
            modelBuilder.ApplyConfiguration(new ListingConfiguration());
            modelBuilder.ApplyConfiguration(new ReviewConfiguration());
            modelBuilder.ApplyConfiguration(new RealtorRatingConfiguration());
            modelBuilder.ApplyConfiguration(new ListingPhotoConfiguration());
            modelBuilder.ApplyConfiguration(new AdminLogConfiguration());
            modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());

            modelBuilder.Entity<RealtorRating>()
    .HasOne(r => r.Realtor)
    .WithMany(u => u.RealtorRatingsReceived)
    .HasForeignKey(r => r.RealtorId)
    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RealtorRating>()
                .HasOne(r => r.Client)
                .WithMany(u => u.RealtorRatingsGiven)
                .HasForeignKey(r => r.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            // modelBuilder.SeedData();
        }
    }
}
