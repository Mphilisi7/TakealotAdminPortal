using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TakealotAdminPortal.Models;
using TakealotAdminPortal.Models.ViewModels;
using TakealotAdminPortal.Services;

namespace TakealotAdminPortal.Controllers
{
    public class AccountController : Controller
    {
        private readonly TakealotDbContext _db;
        private readonly IPasswordHasher _hash;

        public AccountController(TakealotDbContext db, IPasswordHasher hash)
        {
            _db = db; _hash = hash;
        }

        [HttpGet]
        public IActionResult Login() => View(new LoginViewModel());

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var ph = _hash.Hash(vm.Password);
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == vm.Email && u.PasswordHash == ph && u.Role == "Admin");
            if (user == null)
            {
                ViewBag.Error = "Invalid email or password.";
                return View(vm);
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", $"{user.FirstName} {user.LastName}");
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            if (await _db.Users.AnyAsync(u => u.Email == vm.Email))
            {
                ModelState.AddModelError("Email", "Email already registered.");
                return View(vm);
            }

            var user = new User
            {
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Email = vm.Email,
                ContactNumber = vm.ContactNumber,
                Address = vm.Address,
                PasswordHash = _hash.Hash(vm.Password),
                Role = "Admin"
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
