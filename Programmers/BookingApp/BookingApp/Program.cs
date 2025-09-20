using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using FluentValidation;
using FluentValidation.AspNetCore;
using BookingApp.Validators;
using BookingApp.Models.Entities;
using BookingApp.Services;
using BookingApp.Interfaces;
using SmartGreenhouse.Repositories;
using BookingApp.Settings;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.Cookies;

using Microsoft.AspNetCore.Authorization;
using System.Net.NetworkInformation;
using Microsoft.Extensions.FileProviders;
using BookingApp.Seeder;


namespace BookingApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Database

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
                       .ConfigureWarnings(warnings =>
                           warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning))
            );

            // MVC + FluentValidation
            builder.Services.AddControllersWithViews();

        

            // Add services to the container.
            // Identity
            builder.Services.AddIdentity<ApplicationUser, IdentityRole<int>>()
             .AddEntityFrameworkStores<AppDbContext>()
             .AddDefaultTokenProviders();
            //.AddErrorDescriber<Services.IdentityErrorDescriber>();
            builder.Services.Configure<IdentityOptions>(options =>
            {
                options.User.AllowedUserNameCharacters =
                    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+ àáâã´äåºæçèé³¿êëìíîïðñòóôõö÷øùüþÿÀÁÂÃ¥ÄÅªÆÇÈÉ²¯ÊËÌÍÎÏÐÑÒÓÔÕÖ×ØÙÜÞß";
            });


            // Cookie settings
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = new PathString("/Auth/Login");
                options.LogoutPath = new PathString("/Auth/Logout");
                options.AccessDeniedPath = new PathString("/Auth/AccessDenied");
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.ExpireTimeSpan = TimeSpan.FromDays(15);
                options.SlidingExpiration = true;
            });
            // Authorization
            builder.Services.AddAuthorization();


            // DI services

            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<IEmailService, EmailService>();
            //builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IListingService, ListingService>();
            builder.Services.AddScoped<IGoogleAuthService, GoogleAuthService>();
            builder.Services.AddScoped<IGeocodingService, GeocodingService>();
            builder.Services.AddScoped<SearchService>();

            builder.Services.AddScoped<IImageService, ImageService>();
            builder.Services.AddScoped<IFavoriteService, FavoriteService>();
            builder.Services.AddMemoryCache();
            builder.Services.AddHttpClient();

            builder.Services.AddScoped<IRepository<Listing>, Repository<Listing>>();
            builder.Services.AddScoped<IRepository<StayTypes>, Repository<StayTypes>>();
            builder.Services.AddScoped<IRepository<PropertyTypes>, Repository<PropertyTypes>>();
            builder.Services.AddScoped<IRepository<Country>, Repository<Country>>();
            builder.Services.AddScoped<IRepository<Region>, Repository<Region>>();
            builder.Services.AddScoped<IRepository<City>, Repository<City>>();
            builder.Services.AddScoped<IRepository<Address>, Repository<Address>>();
            builder.Services.AddScoped<IRepository<ListingBedrooms>, Repository<ListingBedrooms>>();
            builder.Services.AddScoped<IRepository<ListingAmenities>, Repository<ListingAmenities>>();
            builder.Services.AddScoped<IRepository<Favorite>, Repository<Favorite>>();



            // Settings
            builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));
            builder.Logging.AddConsole();

            builder.Services.AddDistributedMemoryCache(); 
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(60); 
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });



            var app = builder.Build();

            // Seeder roles
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
                string[] roleNames = { "User", "Host" };
                foreach (var roleName in roleNames)
                {
                    if (!await roleManager.RoleExistsAsync(roleName))
                    {
                        await roleManager.CreateAsync(new IdentityRole<int> { Name = roleName });
                    }
                }
            }
            // Middlewares
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            if (app.Environment.IsDevelopment() &&
            builder.Configuration["BROWSERLINK_ENABLED"] != "false")
            {
                
            }

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
                string[] roleNames = { "User", "Host", "Admin" };
                foreach (var roleName in roleNames)
                {
                    if (!await roleManager.RoleExistsAsync(roleName))
                    {
                        await roleManager.CreateAsync(new IdentityRole<int> { Name = roleName });
                    }
                }

                await DbSeeder.SeedUsersAsync(services);  // Call your user seeding here
                await DbSeeder.SeedListingsAsync(services);
            }



            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseSession();


            app.UseRouting();
          
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
