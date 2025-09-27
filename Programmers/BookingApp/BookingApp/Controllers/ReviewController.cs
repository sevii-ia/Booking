using BookingApp.Models.Entities;
using BookingApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Reviews()
        {
            var user = await _userManager.GetUserAsync(User);

            ViewData["CurrentUser"] = user;

            var model = new CommentsViewModel();

            if (User.IsInRole("User"))
            {
                model.UserComments = await _context.Reviews
                    .Where(r => r.ClientId == user.Id)
                    .Select(r => new ReviewItemViewModel
                    {
                        AdTitle = r.Listing.Title,
                        Comment = r.Comment,
                        Rating = r.Rating,
                        AuthorName = user.UserName,
                        CreatedAt = r.CreatedAt
                    })
                    .ToListAsync();
            }
            else if (User.IsInRole("Host"))
            {
                model.HostComments = await _context.Reviews
                    .Where(r => r.Listing.RealtorId == user.Id)
                    .Select(r => new ReviewItemViewModel
                    {
                        AdTitle = r.Listing.Title,
                        Comment = r.Comment,
                        Rating = r.Rating,
                        AuthorName = r.Client.UserName,
                        CreatedAt = r.CreatedAt
                    })
                    .ToListAsync();
            }

            return View("~/Views/User/Reviews.cshtml", model);
        }
    }
}