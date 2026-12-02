using BookingApp.Interfaces;
using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;
using BookingApp.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace BookingApp.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly AppDbContext _dbContext;
        private readonly IRepository<Listing> _listingRepository;

        public UserService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailService emailService,
            AppDbContext dbContext,
            IRepository<Listing> listingRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _dbContext = dbContext;
            _listingRepository = listingRepository;
        }

        public async Task<List<CardsViewModel>> GetUserListingsAsync(int userId)
        {
            var listings = await _listingRepository.GetAsync(
                filter: l => l.RealtorId == userId,
                includeProperties: "Address.City.Region.Country,Photos,Bedrooms,Reviews,FavoritedBy"
            );

            return listings.Select(l => new CardsViewModel
            {
                Id = l.Id,
                Title = l.Title,
                City = l.Address.City.Name,
                Region = l.Address.City.Region.Name,
                Country = l.Address.City.Region.Country.Name,
                Description = l.Description,
                GuestsCount = l.GuestsCount,
                PricePerDay = l.PricePerDay,
                ProvidesCribs = l.ProvidesCribs,
                ReviewsCount = l.Reviews.Count,
                Rating = l.Reviews.Any() ? l.Reviews.Average(r => r.Rating) : 0,
                PhotoUrl = l.Photos.FirstOrDefault()?.Url,
                IsFavorite = l.FavoritedBy.Any(f => f.UserId == userId),
                Bedrooms = l.Bedrooms
                    .Select(b => new BedroomCardViewModel
                    {
                        RoomType = b.RoomType,
                        BedsCount = b.BedsCount
                    })
                    .ToList(),
            }).ToList();
        }


        public async Task UpdateHostProfileAsync(int userId, UpdateUserProfileDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                throw new Exception("Користувача не знайдено");

            user.OwnerType = dto.OwnerType;
            user.UserName = dto.UserName;
            user.LastName = dto.LastName;
            user.Birthday = dto.Birthday;
            user.FirstName = dto.FirstName; // Added
            user.PhoneNumber = dto.PhoneNumber; // Added
            user.Citizenship = dto.Citizenship; // Added
            user.Sex = dto.Sex; // Added
            user.Email = dto.Email; // Added, but email changes may need separate handling

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));

        }
        public async Task UpdateHostAsync(int userId, UpdateHostDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                throw new Exception("Користувача не знайдено");

            user.OwnerType = dto.OwnerType;
            user.LastName = dto.LastName;
            user.Birthday = dto.Birthday;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));

        }

        public async Task RegisterHostAsync(RegisterHostDto dto)
        {
            if ((await _userManager.FindByEmailAsync(dto.Email)) != null)
                throw new Exception("Користувач з таким email вже існує.");

            if ((await _userManager.FindByNameAsync(dto.UserName)) != null)
                throw new Exception("Користувач з таким ім'ям вже існує.");

            var user = new ApplicationUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
                EmailConfirmed = false
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));
            }

            await _userManager.AddToRoleAsync(user, "Host");
            await _signInManager.SignInAsync(user, isPersistent: false);
        }

        public async Task RegisterAsync(RegisterUserDto dto)
        {
            if ((await _userManager.FindByEmailAsync(dto.Email)) != null)
                throw new Exception("Користувач з таким email вже існує.");


            if ((await _userManager.FindByNameAsync(dto.UserName)) != null)
                throw new Exception("Користувач з таким ім'ям вже існує.");

            var user = new ApplicationUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(user, "User");

            await _signInManager.SignInAsync(user, isPersistent: false);
        }
        public async Task LoginAsync(LoginUserDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                throw new Exception("Неправильна пошта або пароль.");
            if (user.LockoutEnd > DateTimeOffset.Now)
                throw new Exception( $"Ваш акаунт заблокований до {user.LockoutEnd.Value.LocalDateTime}", null);

            var result = await _signInManager.PasswordSignInAsync(user, dto.Password, isPersistent: false, lockoutOnFailure: false);
            if (!result.Succeeded)
                throw new Exception("Неправильна пошта або пароль.");
        }
        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }


       public async Task SendPasswordResetCodeAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                throw new Exception("Користувача з такою поштою не знайдено.");

            var code = await _emailService.GenerateCodeAsync(email);
            var subject = "Код підтвердження — Booking";

            var htmlBody = $@"
        <!doctype html>
        <html>
        <head>
        <meta charset='UTF-8'>
        <meta name='viewport' content='width=device-width,initial-scale=1'>
        <style>
            body {{ margin: 0; padding: 0; background: #f4f4f8; font-family: Arial, sans-serif; }}
            .container {{ max-width: 600px; margin: 40px auto; background: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 4px 10px rgba(0,0,0,0.1); }}
            .header {{ background-color: #46818F; color: #fff; padding: 20px; text-align: center; font-size: 22px; font-weight: bold; }}
            .content {{ padding: 30px; color: #333; }}
            .code {{ display: block; background: #eef2ff; color: #46818F; font-size: 28px; font-weight: bold; text-align: center; padding: 20px; margin: 20px auto; width: fit-content; border-radius: 6px; letter-spacing: 4px; }}
            .footer {{ padding: 20px; font-size: 14px; color: #777; text-align: center; background: #f9fafb; }}
        </style>
        </head>
        <body>
        <div class='container'>
            <div class='header'>Livo</div>
            <div class='content'>
            <p>Привіт,</p>
            <p>Ваш код для підтвердження особи:</p>
            <span class='code'>{code}</span>
            <p>Цей код дійсний протягом 10 хвилин. Якщо ви не надсилали цей запит — просто проігноруйте лист.</p>
            </div>
            <div class='footer'>© {DateTime.UtcNow.Year} Livo. Усі права захищені.</div>
        </div>
        </body>
        </html>
        ";

            await _emailService.SendEmailAsync(new[] { email }, subject, htmlBody, isHtml: true);
        }
        public async Task<bool> ValidatePasswordResetCodeAsync(string email, string code)
        {
            return await _emailService.ValidateCodeAsync(email, code);
        }
        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                throw new Exception("Користувача не знайдено.");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, dto.Password);

            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        public async Task SendVerificationCodeAsync(string email)
        {
            var code = await _emailService.GenerateCodeAsync(email);
            var subject = "Код підтвердження реєстрації — Booking";

            var htmlBody = $@"
            <!doctype html>
            <html>
            <head>
            <meta charset='UTF-8'>
            <meta name='viewport' content='width=device-width,initial-scale=1'>
            <style>
                body {{ margin: 0; padding: 0; background: #f4f4f8; font-family: Arial, sans-serif; }}
                .container {{ max-width: 600px; margin: 40px auto; background: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 4px 10px rgba(0,0,0,0.1); }}
                .header {{ background-color: #46818F; color: #fff; padding: 20px; text-align: center; font-size: 22px; font-weight: bold; }}
                .content {{ padding: 30px; color: #333; }}
                .code {{ display: block; background: #eef2ff; color: #46818F; font-size: 28px; font-weight: bold; text-align: center; padding: 20px; margin: 20px auto; width: fit-content; border-radius: 6px; letter-spacing: 4px; }}
                .footer {{ padding: 20px; font-size: 14px; color: #777; text-align: center; background: #f9fafb; }}
            </style>
            </head>
            <body>
            <div class='container'>
                <div class='header'>Livo</div>
                <div class='content'>
                    <p>Привіт,</p>
                    <p>Ваш код для підтвердження реєстрації:</p>
                    <span class='code'>{code}</span>
                    <p>Цей код дійсний протягом <b>10 хвилин</b>. Якщо ви не надсилали цей запит — просто проігноруйте лист.</p>
                </div>
                <div class='footer'>© {DateTime.UtcNow.Year} Livo. Усі права захищені.</div>
            </div>
            </body>
            </html>
            ";

            await _emailService.SendEmailAsync(new[] { email }, subject, htmlBody, isHtml: true);
        }



        public async Task<ApplicationUser> GetUserProfileAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                throw new Exception("Користувача не знайдено");

            return user;
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                throw new Exception("Користувача не знайдено");

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));

            var subject = "Ваш пароль було змінено — Booking";

            var htmlBody = $@"
            <!doctype html>
            <html>
            <head>
            <meta charset='UTF-8'>
            <meta name='viewport' content='width=device-width,initial-scale=1'>
            <style>
                body {{ margin: 0; padding: 0; background: #f4f4f8; font-family: Arial, sans-serif; }}
                .container {{ max-width: 600px; margin: 40px auto; background: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 4px 10px rgba(0,0,0,0.1); }}
                .header {{ background-color: #46818F; color: #fff; padding: 20px; text-align: center; font-size: 22px; font-weight: bold; }}
                .content {{ padding: 30px; color: #333; }}
                .footer {{ padding: 20px; font-size: 14px; color: #777; text-align: center; background: #f9fafb; }}
            </style>
            </head>
            <body>
            <div class='container'>
                <div class='header'>Livo</div>
                <div class='content'>
                    <p>Вітаємо, <b>{user.FirstName ?? user.UserName}</b>!</p>
                    <p>Ваш пароль у сервісі <b>Booking</b> було успішно змінено {DateTime.Now:dd.MM.yyyy HH:mm}.</p>
                    <p>Якщо це були <b>не ви</b> — негайно зв'яжіться з підтримкою.</p>
                </div>
                <div class='footer'>© {DateTime.UtcNow.Year} Livo. Усі права захищені.</div>
            </div>
            </body>
            </html>
            ";

            await _emailService.SendEmailAsync(new[] { user.Email }, subject, htmlBody, isHtml: true);
        }

        public async Task<IdentityResult> UpdateUserAsync(int userId, UpdateUserProfileDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                throw new Exception("Користувача не знайдено");

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Birthday = dto.Birthday;
            user.Email = dto.Email;
            user.UserName = dto.UserName;
            user.PhoneNumber = dto.PhoneNumber;
            if (!string.IsNullOrWhiteSpace(dto.Citizenship))
                user.Citizenship = dto.Citizenship;

            if (!string.IsNullOrWhiteSpace(dto.Sex))
                user.Sex = dto.Sex;

            if (!string.IsNullOrWhiteSpace(dto.OwnerType))
                user.OwnerType = dto.OwnerType;

            if (!string.IsNullOrWhiteSpace(dto.UserPhotoUrl))
                user.UserPhotoUrl = dto.UserPhotoUrl;


            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
            }

            return result;
        }

        public async Task UpdateBookingStatusAsync(int bookingId, string newStatus, int userId)
        {
            var booking = await _dbContext.Bookings
                .Include(b => b.Listing)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null)
                throw new Exception("Бронювання не знайдено.");

            if (booking.Listing.RealtorId != userId)
                throw new Exception("Ви не маєте прав для зміни статусу цього бронювання.");

            if (!Enum.TryParse<BookingStatus>(newStatus, out var parsedStatus))
                throw new Exception("Невалідний статус бронювання.");

            booking.Status = parsedStatus;
            _dbContext.Bookings.Update(booking);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<BookingDto>> GetUserBookingsAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            var roles = await _userManager.GetRolesAsync(user);
            bool isHost = roles.Contains("Host");

            IQueryable<Booking> query;

            if (isHost)
            {
                query = _dbContext.Bookings
                    .Where(b => b.Listing.RealtorId == userId)
                    .Include(b => b.Listing)
                        .ThenInclude(l => l.Photos)
                    .Include(b => b.Listing.Address)
                        .ThenInclude(a => a.City)
                            .ThenInclude(c => c.Region)
                                .ThenInclude(r => r.Country)
                    .Include(b => b.Client);
            }
            else
            {
                query = _dbContext.Bookings
                    .Where(b => b.ClientId == userId)
                    .Include(b => b.Listing)
                        .ThenInclude(l => l.Photos)
                    .Include(b => b.Listing.Address)
                        .ThenInclude(a => a.City)
                            .ThenInclude(c => c.Region)
                                .ThenInclude(r => r.Country)
                    .Include(b => b.Client);
            }

            var bookings = await query.Select(b => new BookingDto
            {
                Id = b.Id,
                ListingId = b.ListingId,
                ListingTitle = b.Listing.Title,
                Location = $"{b.Listing.Address.City.Name}, {b.Listing.Address.City.Region.Name}, {b.Listing.Address.City.Region.Country.Name}",
                CheckInTime = b.CheckInDate,
                CheckOutTime = b.CheckOutDate,
                TotalPrice = b.TotalPrice,
                Status = b.Status.ToString(), // Convert the BookingStatus enum to a string.
                ClientId = b.ClientId,
                CreatedAt = b.CreatedAt,
                PhotoUrl = b.Listing.Photos.FirstOrDefault() != null ? b.Listing.Photos.FirstOrDefault().Url : null,
                ClientFirstName = b.FirstName,
                ClientLastName = b.LastName,
                ClientEmail = b.Email,
                ClientPhoneNumber = b.PhoneNumber
            }).ToListAsync();

            return bookings;
        }


    };
}

