using FloralShop.Data;
using FloralShop.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FloralShop.Controllers
{
    public class UserController : Controller
    {
        private readonly FlowerShopContext _context;

        public UserController(FlowerShopContext context)
        {
            _context = context;
        }

        // ================= REGISTER =================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string Username, string Password, string F_Name, string L_Name, string P_No, string Address)
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                ViewBag.error = "Username and Password are required";
                return View();
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == Username);
            if (existingUser != null)
            {
                ViewBag.error = "Username already exists";
                return View();
            }

            // Customer Role
            var customerRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Customer");

            // Create User with hashed password
            var user = new User
            {
                Username = Username,
                RoleId = customerRole.RoleId
            };

            var hasher = new PasswordHasher<User>();
            user.Password = hasher.HashPassword(user, Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Create Customer
            var customer = new Customer
            {
                UserId = user.UserId,
                FName = F_Name,
                LName = L_Name,
                PNo = P_No,
                Address = Address,
                CreatedAt = DateTime.Now
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        // ================= LOGIN =================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string log_username, string log_password)
        {
            var user = await _context.Users.Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == log_username);

            if (user != null)
            {
                var hasher = new PasswordHasher<User>();
                var result = hasher.VerifyHashedPassword(user, user.Password, log_password);

                if (result == PasswordVerificationResult.Success)
                {
                    // ✅ Set session
                    HttpContext.Session.SetInt32("UserID", user.UserId);
                    HttpContext.Session.SetString("Username", user.Username);
                    HttpContext.Session.SetString("Role", user.Role.RoleName);

                    // ✅ Redirect based on role
                    if (user.Role.RoleName == "Admin")
                        return RedirectToAction("Index", "Admin");  // Admin Dashboard
                    else
                        return RedirectToAction("Index", "Home");   // Customer Home
                }
            }

            ViewBag.error = "Invalid Username or Password";
            return View();
        }

        // ================= LOGOUT =================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ================= PROFILE / MY ACCOUNT =================
        public async Task<IActionResult> MyAccount()
        {
            var userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null)
                return RedirectToAction("Login");

            var customer = await _context.Customers
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            return View(customer);
        }
    }
}
