//using BookingApp.Interfaces;
//using BookingApp.Models.Dtos;
//using BookingApp.Models.Entities;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.IdentityModel.Tokens;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Security.Cryptography;
//using System.Text;

//namespace BookingApp.Services
//{
//    public class AuthService : IAuthService
//    {
//        private readonly IRepository<RefreshToken> refreshRepo;
//        private readonly IConfiguration _config;
//        private readonly UserManager<ApplicationUser> _userManager;

//        public AuthService(IRepository<RefreshToken> refreshRepo, IConfiguration config, UserManager<ApplicationUser> userManager)
//        {
//            this.refreshRepo = refreshRepo;
//            _config = config;
//            _userManager = userManager;

//        }
//        public async Task<string> CreateAndSaveRefreshTokenAsync(ApplicationUser user)
//        {
//            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

//            var refresh = new RefreshToken
//            {
//                Token = token,
//                CreatedAt = DateTime.UtcNow,
//                ExpiresAt = DateTime.UtcNow.AddDays(7),
//                IsActive = true,
//                UserId = user.Id
//            };

//            await refreshRepo.AddAsync(refresh);
//            await refreshRepo.SaveAsync();

//            return token;
//        }

//        public async Task<AuthResultDto> GenerateAuthTokensAsync(ApplicationUser user)
//        {
//            var accessToken = await GenerateJwtToken(user);
//            var refreshToken = await CreateAndSaveRefreshTokenAsync(user);

//            return new AuthResultDto
//            {
//                AccessToken = accessToken,
//                RefreshToken = refreshToken,
//                ExpiresAt = DateTime.UtcNow.AddDays(15)
//            };
//        }

//        public async Task<string> GenerateJwtToken(ApplicationUser user)
//        {
//            var tokenHandler = new JwtSecurityTokenHandler();
//            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);

//            var claims = new List<Claim>
//            {
//                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
//                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
//                new Claim(ClaimTypes.Name, user.UserName ?? "")
//            };

//            var roles = await _userManager.GetRolesAsync(user);
//            foreach (var role in roles)
//            {
//                claims.Add(new Claim(ClaimTypes.Role, role));
//            }

//            var tokenDescriptor = new SecurityTokenDescriptor
//            {
//                Subject = new ClaimsIdentity(claims),
//                Expires = DateTime.UtcNow.AddDays(15),
//                SigningCredentials = new SigningCredentials(
//                    new SymmetricSecurityKey(key),
//                    SecurityAlgorithms.HmacSha256Signature),
//                Issuer = _config["Jwt:Issuer"],
//                Audience = _config["Jwt:Audience"]
//            };

//            var token = tokenHandler.CreateToken(tokenDescriptor);
//            return tokenHandler.WriteToken(token);
//        }
//        public async Task<AuthResultDto> RefreshTokensAsync(string refreshToken)
//        {
//            var tokens = await refreshRepo.FindAsync(r =>
//                r.Token == refreshToken &&
//                r.IsActive &&
//                r.ExpiresAt > DateTime.UtcNow);

//            var oldToken = tokens.FirstOrDefault();

//            if (oldToken == null)
//                throw new SecurityTokenException("Невалідний або протермінований refresh токен");

//            oldToken.IsActive = false;
//            oldToken.RevokedAt = DateTime.UtcNow;
//            await refreshRepo.UpdateAsync(oldToken);
//            await refreshRepo.SaveAsync();

//            var user = oldToken.User;

//            var newAccessToken = await GenerateJwtToken(user);
//            var newRefreshToken = await CreateAndSaveRefreshTokenAsync(user);

//            return new AuthResultDto
//            {
//                AccessToken = newAccessToken,
//                RefreshToken = newRefreshToken,
//                ExpiresAt = DateTime.UtcNow.AddDays(15)
//            };
//        }
//    }
//}

