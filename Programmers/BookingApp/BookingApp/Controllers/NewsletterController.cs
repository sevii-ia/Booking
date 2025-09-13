using BookingApp.Interfaces;
using BookingApp.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.Controllers
{
    [Authorize]
    public class NewsletterController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;

        public NewsletterController(UserManager<ApplicationUser> userManager, IEmailService emailService)
        {
            _userManager = userManager;
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> Toggle()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            user.IsSubscribedToNewsletter = !user.IsSubscribedToNewsletter;
            await _userManager.UpdateAsync(user);

            string subject;
            string body;

            if (user.IsSubscribedToNewsletter)
            {
                subject = "Ви підписались на розсилку";
                body = "Дякуємо, що підписались на нашу розсилку! Очікуйте нові пропозиції та оновлення 📨.";
            }
            else
            {
                subject = "Ви відписались від розсилки";
                body = "Ви відписались від нашої розсилки. Якщо передумаєте — можете підписатись у будь-який момент.";
            }

            await _emailService.SendEmailAsync(new[] { user.Email }, subject, body, false);

            TempData["NewsletterMessage"] = subject;
            return RedirectToAction("Newsletter", "Profile");
        }
    
    }
}
