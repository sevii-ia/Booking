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
                body = $@"
            <html>
                <body style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px;'>
                    <div style='max-width: 600px; margin: auto; background: #ffffff; border-radius: 12px; padding: 20px; text-align: center; box-shadow: 0 4px 10px rgba(0,0,0,0.1);'>
                        <h1 style='color: #09B3C8; font-size: 28px; margin-bottom: 10px;'>Livo</h1>
                        <p style='color: #333333; font-size: 16px; line-height: 1.5;'>
                            Дякуємо, що <strong>підписались</strong> на нашу розсилку! <br/>
                            Очікуйте нові пропозиції та оновлення .
                        </p>
                    </div>
                </body>
            </html>";
            }
            else
            {
                subject = "Ви відписались від розсилки";
                body = $@"
            <html>
                <body style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px;'>
                    <div style='max-width: 600px; margin: auto; background: #ffffff; border-radius: 12px; padding: 20px; text-align: center; box-shadow: 0 4px 10px rgba(0,0,0,0.1);'>
                        <h1 style='color: #09B3C8; font-size: 28px; margin-bottom: 10px;'>Livo</h1>
                        <p style='color: #333333; font-size: 16px; line-height: 1.5;'>
                            Ви успішно <strong>відписались</strong> від нашої розсилки.<br/>
                            Якщо передумаєте — завжди можна підписатись у профілі.
                        </p>
                    </div>
                </body>
            </html>";
            }

            await _emailService.SendEmailAsync(new[] { user.Email }, subject, body, isHtml: true);

            TempData["NewsletterMessage"] = subject;
            return RedirectToAction("Newsletter", "Profile");
        }


    }
}
