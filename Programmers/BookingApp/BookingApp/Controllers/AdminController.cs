using BookingApp.Models.Entities;
using BookingApp.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public AdminController(UserManager<ApplicationUser> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(MapToDto(users));
        }

        public async Task<IActionResult> Clients()
        {
            var clients = await _userManager.GetUsersInRoleAsync("User");
            return View("Index", MapToDto(clients));
        }

        public async Task<IActionResult> Hosts()
        {
            var hosts = await _userManager.GetUsersInRoleAsync("Host");
            return View("Index", MapToDto(hosts));
        }

        public async Task<IActionResult> Realtors()
        {
            var realtors = await _userManager.GetUsersInRoleAsync("Realtor");
            return View("Index", MapToDto(realtors));
        }

        [HttpPost]
        public async Task<IActionResult> Block(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                TempData["Error"] = "Користувача не знайдено.";
                return RedirectToAction("Index");
            }

            user.IsBlocked = !user.IsBlocked;
            await _userManager.UpdateAsync(user);

            var admin = await _userManager.GetUserAsync(User);
            _context.AdminLogs.Add(new AdminLog
            {
                AdminId = admin.Id,
                TargetId = user.Id,
                Action = user.IsBlocked ? "Blocked user" : "Unblocked user",
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            TempData["Info"] = $"Користувача {(user.IsBlocked ? "заблоковано" : "розблоковано")}.";
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Logs()
        {
            var logs = await _context.AdminLogs.Include(l => l.Admin).ToListAsync();
            return View(logs);
        }

        [HttpGet]
        public IActionResult CreateAdmin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAdmin(RegisterUserDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.UserName,
                LastName = string.Empty
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Admin");
                TempData["Info"] = "Адміністратора створено успішно.";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        private List<UserAdminViewDto> MapToDto(IEnumerable<ApplicationUser> users)
        {
            var result = new List<UserAdminViewDto>();
            foreach (var user in users)
            {
                var roles = _userManager.GetRolesAsync(user).Result;
                result.Add(new UserAdminViewDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    IsBlocked = user.IsBlocked,
                    Roles = roles.ToList()
                });
            }
            return result;
        }
    }
}