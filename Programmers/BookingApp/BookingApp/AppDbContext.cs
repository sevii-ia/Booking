using BookingApp.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using BookingApp.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace BookingApp
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        public AppDbContext() : base() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<AdminLog> AdminLogs { get; set; }
        public DbSet<Amenities> Amenities { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<CityPhoto> CityPhotos { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<Listing> Listings { get; set; }
        public DbSet<ListingAmenities> ListingAmenities { get; set; }
        public DbSet<ListingAvailability> ListingAvailability { get; set; }
        public DbSet<ListingBedrooms> listingBedrooms { get; set; }
        public DbSet<ListingCategories> listingCategories { get; set; }
        public DbSet<ListingPhoto> ListingPhotos { get; set; }
        public DbSet<PropertyTypes> PropertyTypes { get; set; }
        public DbSet<RealtorRating> RealtorRatings { get; set; }  
        //public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<StayTypes> StayTypes { get; set; }
        public DbSet<Favorite> Favorites { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            modelBuilder.SeedData();
        }
    }
}
