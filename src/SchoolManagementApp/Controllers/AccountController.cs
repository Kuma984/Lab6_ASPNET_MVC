using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagementApp.Data;
using SchoolManagementApp.Models;

namespace SchoolManagementApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly SchoolDbContext _context;

        public AccountController(SchoolDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Username) || string.IsNullOrWhiteSpace(model.Password))
            {
                ViewBag.ErrorMessage = "Please enter both username and password.";
                return View(model);
            }

            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Username == model.Username && u.Password == model.Password);

            if (user == null)
            {
                ViewBag.ErrorMessage = "Invalid username or password. Please try again or reset your password.";
                return View(model);
            }

            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("FullName", user.FullName ?? user.Username);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult ResetPassword()
        {
            return View(new ResetPasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Username) ||
                string.IsNullOrWhiteSpace(model.Email) ||
                string.IsNullOrWhiteSpace(model.NewPassword))
            {
                ViewBag.ErrorMessage = "All fields are required.";
                return View(model);
            }

            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Username == model.Username && u.Email == model.Email);

            if (user == null)
            {
                ViewBag.ErrorMessage = "No matching user found with that username and email.";
                return View(model);
            }

            user.Password = model.NewPassword;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Password reset successfully. Please log in with your new password.";
            return RedirectToAction(nameof(Login));
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
    }
}
