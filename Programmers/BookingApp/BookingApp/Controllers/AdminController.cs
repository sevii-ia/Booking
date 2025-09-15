using BookingApp.Models.Entities;
using BookingApp.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookingApp.Models.ViewModels;
using System.Data;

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
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            return View(user);
        }
        [HttpGet]
        public async Task<IActionResult> Block(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                TempData["Error"] = "Користувача не знайдено.";
                return RedirectToAction("Admin");
            }

            var vm = new BlockUserViewModel
            {
                UserId = user.Id,
                LockoutEnd = user.LockoutEnd?.DateTime
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Block(BlockUserViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId.ToString());
            if (user == null) return NotFound();

            if (model.LockoutEnd.HasValue)
                await _userManager.SetLockoutEndDateAsync(user, model.LockoutEnd.Value);
            else
                await _userManager.SetLockoutEndDateAsync(user, null);

            TempData["Info"] = model.LockoutEnd.HasValue
                ? $"Користувача заблоковано до {model.LockoutEnd.Value:g}"
                : "Користувача розблоковано";

            return RedirectToAction("Admin");
        }
        [HttpPost]
        public async Task<IActionResult> Unblock(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound();

            await _userManager.SetLockoutEndDateAsync(user, null);
            TempData["Info"] = $"Користувача {user.Email} розблоковано";

            return RedirectToAction("Admin");
        }


        public async Task<IActionResult> Admin(string role = null, string status = null)
        {
            //var users = await _userManager.Users.ToListAsync();
            //return View(MapToDto(users));
            var users = await _userManager.Users.ToListAsync();

            var userDtos = MapToDto(users);

            if (!string.IsNullOrEmpty(role))
            {
                userDtos = userDtos.Where(u => u.Roles.Contains(role)).ToList();
            }

            if (!string.IsNullOrEmpty(status))
            {
                if (status == "blocked")
                    userDtos = userDtos.Where(u => u.IsBlocked).ToList();
                else if (status == "active")
                    userDtos = userDtos.Where(u => !u.IsBlocked).ToList();
            }

            ViewData["SelectedRole"] = role;
            ViewData["SelectedStatus"] = status;

            return View(userDtos);
        }

        public async Task<IActionResult> Clients()
        {
            var clients = await _userManager.GetUsersInRoleAsync("User");
            return View("Admin", MapToDto(clients));
        }

        public async Task<IActionResult> Hosts()
        {
            var hosts = await _userManager.GetUsersInRoleAsync("Host");
            return View("Admin", MapToDto(hosts));
        }

        public async Task<IActionResult> Realtors()
        {
            var realtors = await _userManager.GetUsersInRoleAsync("Realtor");
            return View("Admin", MapToDto(realtors));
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
                return RedirectToAction("Admin");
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
                    IsBlocked = user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.UtcNow,
                    Roles = roles.ToList()
                });
            }
            return result;
        }
    }
}