using BookingApp.Interfaces;
using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using System.Text.Json;

namespace BookingApp.Services
{
    public class GoogleAuthService : IGoogleAuthService
    {
        private readonly IConfiguration _config;
        private readonly UserManager<ApplicationUser> _userManager;
        //private readonly IAuthService _authService;
        private readonly HttpClient _httpClient;

        public GoogleAuthService(IConfiguration config,
        UserManager<ApplicationUser> userManager,
        //IAuthService authService,
        IHttpClientFactory httpClientFactory)
        {
            _config = config;
            _userManager = userManager;
            //_authService = authService;
            _httpClient = httpClientFactory.CreateClient();
        }


        public async Task<ApplicationUser> ExternalLoginUserAsync(string code)
        {
            var redirectUri = _config["GoogleOAuth:RedirectUri"];

            var tokenResponse = await _httpClient.PostAsync("https://oauth2.googleapis.com/token",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
            { "code", code },
            { "client_id", _config["GoogleOAuth:ClientId"]! },
            { "client_secret", _config["GoogleOAuth:ClientSecret"]! },
            { "redirect_uri", redirectUri! },
            { "grant_type", "authorization_code" }
                }));

            tokenResponse.EnsureSuccessStatusCode();
            var tokenData = JsonSerializer.Deserialize<GoogleTokenResponse>(
                await tokenResponse.Content.ReadAsStringAsync())!;

            var userInfoResponse = await _httpClient.GetAsync($"https://www.googleapis.com/oauth2/v2/userinfo?access_token={tokenData.AccessToken}");
            userInfoResponse.EnsureSuccessStatusCode();
            var googleUser = JsonSerializer.Deserialize<GoogleUserInfo>(
                await userInfoResponse.Content.ReadAsStringAsync())!;

            var normalizedEmail = _userManager.NormalizeEmail(googleUser.Email);
            var user = await _userManager.Users
                .Where(u => u.NormalizedEmail == normalizedEmail)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                user = new ApplicationUser
                {
                    Email = googleUser.Email,
                    UserName = googleUser.Email,
                    FirstName = googleUser.FirstName,
                    LastName = googleUser.LastName,
                    UserPhotoUrl = googleUser.Picture,
                    EmailConfirmed = googleUser.EmailConfirmed,
                    Citizenship = googleUser.Locale,  
                    CreatedAt = DateTime.UtcNow
                };
                await _userManager.CreateAsync(user);
            }

            return user;
        }


    }
}
